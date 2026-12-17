# UltraGrid – ヘッダーのテキストを折り返して表示する方法

UltraGrid の列ヘッダーのテキストを、折り返して表示するサンプルです。
`DisplayLayout.Override` の `WrapHeaderText` を `DefaultableBoolean.True` にしています。

詳しい解説は、KB 記事「[UltraGrid – ヘッダーのテキストを折り返して表示する方法](https://kb.jp.infragistics.com/?p=8686)」を参照してください。

## ポイント

- [Form1.cs](KB8686_SampleApp1/Form1.cs): `ultraGrid1_InitializeLayout` で `e.Layout.Override.WrapHeaderText` を `True` にし、長いヘッダーを持つ列の幅を 80 にして折り返しを確認しやすくしています。

## 実行方法

Visual Studio でソリューション `KB8686_SampleApp1.sln` を開いて実行してください。
ターゲットフレームワークは net6.0-windows です。パッケージの復元には、Infragistics の NuGet フィードが必要です。 NuGet パッケージは `Infragistics.WinForms.WinGrid` 22.1.33 です。`dotnet build` でビルドできることを確認しています。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
