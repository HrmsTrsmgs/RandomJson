using FluentAssertions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace RandomJson.Tests
{
    /// <summary>
    /// JSONファイルへのデータの出力を検証します。
    /// </summary>
    public class OutputerTests
    {
        /// <summary>
        /// ネストしたデータをファイルに出力した結果、その構造と各値が保たれることを検証します。
        /// </summary>
        [Fact]
        public async Task 指定したJSONデータの内容がファイルに出力される()
        {
            var data = new JObject
            {
                ["name"] = "商品",
                ["items"] = new JArray(
                    new JObject
                    {
                        ["price"] = 12.5,
                        ["available"] = true
                    },
                    JValue.CreateNull(),
                    "備考")
            };
            var outputer = new Outputer();
            var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

            try
            {
                await outputer.OutputFile(data, filePath);

                using var json = JsonDocument.Parse(File.ReadAllText(filePath));
                using var expected = JsonDocument.Parse(
                    """
                    {
                        "name": "商品",
                        "items": [
                            { "price": 12.5, "available": true },
                            null,
                            "備考"
                        ]
                    }
                    """);
                JsonElement.DeepEquals(json.RootElement, expected.RootElement).Should().BeTrue();
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        /// <summary>
        /// 文字列、真偽値、null、数値の4回と、ルートオブジェクト、配列、
        /// ネストしたオブジェクトの終了の3回に対応する書き込み通知の合計を検証します。
        /// </summary>
        [Fact]
        public async Task 値とコンテナーの数に応じた回数だけ書き込みイベントが通知される()
        {
            var data = JObject.Parse("""{"items": ["商品", true, null, {"price": 12.5}]}""");
            var outputer = new Outputer();
            var notificationCount = 0;
            outputer.WroteDataEvent += (_, _) => notificationCount++;
            var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

            try
            {
                await outputer.OutputFile(data, filePath);

                notificationCount.Should().Be(7);
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        /// <summary>
        /// Formatting.Noneを指定した場合に、整形用の改行や空白がないJSONが出力されることを検証します。
        /// </summary>
        [Fact]
        public async Task 整形なしを指定すると改行や余分な空白のないJSONが出力される()
        {
            var data = JObject.Parse("""{"items": [{"name": "sample"}, true]}""");
            var outputer = new Outputer();
            var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

            try
            {
                await outputer.OutputFile(data, filePath, Formatting.None);

                File.ReadAllText(filePath).Should().Be("""{"items":[{"name":"sample"},true]}""");
            }
            finally
            {
                File.Delete(filePath);
            }
        }

        /// <summary>
        /// 出力形式を省略すると、オブジェクトのプロパティが括弧とは別の行にインデントされることを検証します。
        /// </summary>
        [Fact]
        public async Task 出力形式を指定しないとプロパティが改行されインデントされる()
        {
            var data = JObject.Parse("""{"name":"sample"}""");
            var outputer = new Outputer();
            var filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.json");

            try
            {
                await outputer.OutputFile(data, filePath);

                var lines = File.ReadAllLines(filePath);
                lines.First().Trim().Should().Be("{");
                lines.Should().Contain(it => it.TrimStart().StartsWith("\"name\"", StringComparison.Ordinal) && char.IsWhiteSpace(it[0]));
                lines.Last().Trim().Should().Be("}");
            }
            finally
            {
                File.Delete(filePath);
            }
        }
    }
}
