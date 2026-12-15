# 生活期限ボード

C# / Blazor WebAssemblyで作る、支払い・ポイント期限・予約・在庫切れ予定を管理する小さなWebアプリです。

## できること

- 期限の追加・編集・削除
- 分類ごとの絞り込み、名前・メモでの検索、完了済みを隠す切り替え
- 期限が近い順の表示
- 期限切れ、7日以内の件数表示
- 今月の支払い予定額の合計
- 毎月繰り返す期限の完了時に、翌月へ自動で進める
- ブラウザのlocalStorageへの保存

データは使っているブラウザ内に保存されます。スマホとPCでは別々に保存されるため、同期機能は今後の改善候補です。

## ローカルで動かす

.NET 8 SDKをインストールしたうえで、このフォルダで実行します。

```powershell
dotnet run
```

表示されたURLをブラウザで開いてください。

## GitHub Pagesで公開する

1. GitHubに新しいリポジトリを作る
2. このフォルダの中身をpushする
3. GitHubのリポジトリで `Settings` → `Pages` を開く
4. `Build and deployment` のSourceを `GitHub Actions` にする
5. `main` ブランチへpushすると、`.github/workflows/deploy.yml` が公開処理を行う

## 学習ポイント

- Razorコンポーネントとイベント処理
- C#のモデルクラスとLINQ
- DateOnlyによる日付計算
- JavaScript interopとlocalStorage
- GitHub Actionsによる自動公開
