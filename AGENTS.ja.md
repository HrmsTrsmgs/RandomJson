## 共通指示の参照先

共通正本は codex-workflows の `abfd81081331f719d78072089c064373fd25c543`。下記の版に一致する導入版を優先し、一致しなければ同梱版を使う。

- 共通指示 2026-12-23.1 · [日本語の同梱版](docs/ai-instructions/shared/common-guidance.ja.md)
- C#/.NET · [日本語の同梱版](docs/ai-instructions/shared/csharp-conventions/SKILL.ja.md)
- TDD 2026-12-22.1 · [日本語の同梱版](docs/ai-instructions/shared/tdd-workflow/SKILL.ja.md)

用途ごとに共通の参照先を一つ選ぶ。以下の旧共通版指定には上記を優先する。プロジェクト固有のコマンド・例外・承認条件・停止位置は引き続き適用する。

# RandomJson 作業指示

共通指示 2026-12-22.1（codex-workflows の 8e945a244e73d9d1519999e05a4ade7cb958b08f）を適用し、以下の旧版の共通指示・委任規則に優先する。共通指示の正本を利用できない場合は、作業前に利用可能な指示を確認する。Codexでは、TDDに伴う一般作業も既存の進行役が直接割り当て、検証と差し戻しを取りまとめる。TDD以外は会話担当が直接割り当てる。

## 開発の入口

* このリポジトリはJSONのテストデータを生成する。既存の利用方法と生成結果の契約を確認してから変更する。
* C#/.NETの作業には csharp-conventions を使う。振る舞いの追加・変更・不具合修正には tdd-workflow を使い、振る舞いを維持するリファクタリングは同Skillの references/run.md から進める。
* 共通指示の作業ツリー、レビュー、コミット、push、GitHub Projectsの規則に従う。確認済みの仕様と未確定の案を区別する。

---

# 作業指示

## サブエージェントの運用

共通指示の正本は `codex-workflows/instructions/AGENTS.md`（版 `2026-12-05.2`、出典コミット `8188d5497a9f0df48a5b7a339e7fb64e22d32e4d`）。

* 調査・設計・実装・テスト・レビューなどの作業は、原則としてサブエージェントを起動して委任する。主担当（統括）はユーザーとの対話、全体目標・確定事項の管理、作業の分割と指示、進捗管理、成果の確認と統合を担当する。単純で短時間に終わる作業は主担当が直接行ってよい。
* 委任はコンテキストの分離を目的とし、並列化できない作業にも適用する。独立した作業は並行して委任する。サブエージェントには担当範囲・目的・制約・完了条件と必要な情報を渡し、主担当は判断に必要な結果・根拠・未解決事項を受け取る。必要に応じてエージェント間通信で質問・追加指示・途中経過の確認を行う。
* 作業結果の確認や追加調査・修正に備え、担当領域のサブエージェントは再利用可能な間は維持する。同じ領域の追加作業は原則として同じエージェントに依頼し、担当の知識とコンテキストを再利用する。担当の継続が不要になった時点で終了してよい。工程別の情報制限・担当分離を優先し、再利用できない場合は必要な情報を引き継ぐ。別チャットや環境移行後の存続は前提としない。
* サブエージェントへの委任は、委任機能を利用できる統括モデルから、実在する委任ツールで起動可能と確認できたモデルへだけ行う。起動できないモデル・環境では、統括が現在の設定のまま作業を担当し、モデルを無断で変更しない。RGRの担当割り当てと統括による代行は指定されたモデル方針に従う。

複数項目を扱うチャットでは、Codexの作業完了・報告・レビュー依頼・判断や承認待ちの末尾に、全体の件数とともに作業ツリー名も示す。複数の作業ツリーを扱う場合は、リポジトリ名と作業ツリー名でそれぞれ示す。

## Assessing existing structure

Assess design soundness against responsibilities and constraints. Verify user approval from explicit instructions or records of their decisions. An existing structure alone establishes neither. Report design concerns when the rationale cannot be confirmed, such as a class split across multiple files.
