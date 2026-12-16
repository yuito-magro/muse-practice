# 生活期限ボード

C# / Blazor WebAssemblyで作る、支払い・ポイント期限・予約・在庫切れ予定を管理する小さなWebアプリです。

公開URL: https://yuito-magro.github.io/muse-practice/

## できること

- 期限の追加・編集・削除・完了
- 分類ごとの絞り込み、名前・メモでの検索、完了済みを隠す切り替え
- 分類ごとの色分けバッジ
- 期限が近い順の表示、期限切れ・3日以内の強調表示と警告バナー
- 期限切れ、7日以内の件数表示
- 今月から6か月分の支払い予定グラフ（繰り返しは次回以降も見込む）
- 繰り返し（毎週・毎月・毎年）。完了すると次回の期限へ自動で進む
- 入力チェック（名前必須、文字数、金額の範囲など）
- ブラウザのlocalStorageへの保存
- PWA対応：スマホのホーム画面に追加でき、オフラインでも開ける
- データのエクスポート／インポート（JSONファイル）

データは使っているブラウザ内に保存されます。スマホとPCでは別々に保存されるため、
移したいときはエクスポートしたJSONをもう一方の端末でインポートしてください。
自動同期（サーバー保存）は今後の改善候補です。

## スマホのホーム画面に追加する

- iPhone（Safari）：公開URLを開く → 共有ボタン → 「ホーム画面に追加」
- Android（Chrome）：公開URLを開く → メニュー → 「ホーム画面に追加」または「アプリをインストール」

## ローカルで動かす

.NET 8 SDKをインストールしたうえで、このフォルダで実行します。

```powershell
dotnet run
```

表示されたURLをブラウザで開いてください。
なお開発中はService Workerが素通し版になるため、オフライン動作はpublish後に有効になります。

## GitHub Pagesで公開する

1. GitHubに新しいリポジトリを作る
2. このフォルダの中身をpushする
3. GitHubのリポジトリで `Settings` → `Pages` を開く
4. `Build and deployment` のSourceを `GitHub Actions` にする
5. `main` ブランチへpushすると、`.github/workflows/deploy.yml` が公開処理を行う

## ファイル構成

```text
├─ LifeDeadlineBoard.csproj   プロジェクト設定（.NET 8、Blazor、PWA設定）
├─ Program.cs                 アプリの起動処理
├─ App.razor                  画面の振り分け（ルーティング）
├─ Pages/Home.razor           メイン画面。表示と操作の中心
├─ Layout/MainLayout.razor    全画面共通の枠
├─ Models/DeadlineItem.cs     期限データの形と繰り返し計算
├─ Services/DeadlineStore.cs  保存・読み込み、エクスポート／インポート
└─ wwwroot/
   ├─ index.html              最初に開かれるHTML
   ├─ css/app.css             見た目のデザイン
   ├─ js/app.js               ダウンロード用の小さなJS
   ├─ manifest.json           PWA設定（名前・アイコン）
   ├─ service-worker.js       開発用の素通し版
   ├─ service-worker.published.js  公開用のオフラインキャッシュ版
   └─ icon-192.png / icon-512.png  アプリアイコン
```

## 学習ポイント

- Razorコンポーネントとイベント処理
- C#のモデルクラスとLINQ
- DateOnlyによる日付計算
- JavaScript interopとlocalStorage
- PWA（manifest / Service Worker）
- GitHub Actionsによる自動公開
