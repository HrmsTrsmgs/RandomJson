using FluentAssertions;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;

namespace RandomJson.Tests
{
    /// <summary>
    /// JSONに対応するランダムなデータの生成結果を検証します。
    /// </summary>
    public class RandamDataCreaterTests
    {
        /// <summary>
        /// 指定したデータ数と、生成されたルートオブジェクト配下のデータ数が一致することを検証します。
        /// </summary>
        [Fact]
        public async Task 設定したデータ数のデータが生成される()
        {
            var creater = new RandamDataCreater(new Settings { DataCount = 50 });

            var data = await creater.CreateAsync();

            using var json = JsonDocument.Parse(data.ToString());
            json.RootElement.EnumerateObject().Sum(it => CountData(it.Value)).Should().Be(50);
        }

        /// <summary>
        /// データの生成が完了するまでに、指定したデータ数と同じ回数の生成通知を受け取ることを検証します。
        /// </summary>
        [Fact]
        public async Task 設定したデータ数と同じ回数だけデータ生成イベントが通知される()
        {
            var creater = new RandamDataCreater(new Settings { DataCount = 50 });
            var notificationCount = 0;
            creater.DataCreatedEvent += (_, _) => notificationCount++;

            await creater.CreateAsync();

            notificationCount.Should().Be(50);
        }

        /// <summary>
        /// 指定したJSONの値自体と、その配下のすべての値をそれぞれ1件として数えます。
        /// </summary>
        /// <param name="element">数える対象のJSONの値。</param>
        /// <returns>指定した値と配下の値の合計件数。</returns>
        static int CountData(JsonElement element) =>
            element.ValueKind switch
            {
                JsonValueKind.Object => 1 + element.EnumerateObject().Sum(it => CountData(it.Value)),
                JsonValueKind.Array => 1 + element.EnumerateArray().Sum(CountData),
                _ => 1
            };
    }
}
