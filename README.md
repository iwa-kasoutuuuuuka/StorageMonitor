<img src="StorageMonitor/Assets/icon.png" width="96" align="right" alt="icon">

# StorageMonitor (ストレージモニター)

[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Release](https://img.shields.io/github/v/release/iwa-kasoutuuuuuka/StorageMonitor)](https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases/latest)

**[日本語](#日本語) | [English](#english)**

**複数のストレージを 1 画面でまとめて監視する Windows 用デスクトップアプリ。**<br>
**A Windows desktop app that monitors all of your storage drives on one screen.**

### ⬇ ダウンロード / Download

| | |
|---|---|
| **exe (最新版 / latest)** | **[StorageMonitor.exe をダウンロード / Download StorageMonitor.exe](https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases/latest/download/StorageMonitor.exe)** |
| リリース一覧 / All releases | <https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases> |
| 必要なもの / Requires | Windows 10/11 x64 + [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) |

> exe はリポジトリのファイル一覧ではなく、**[Releases](https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases/latest) ページの「Assets」** にあります。<br>
> The exe is not in the repository file list — it is attached under **"Assets" on the [Releases](https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases/latest) page**.

![タイル表示 / Tile view](docs/screenshot-tile.png)

---

<a id="日本語"></a>

# 日本語

Windows 11 のタスクマネージャー (パフォーマンス タブ) はディスクを 1 台ずつ切り替えて見る作りのため、
USB ストレージを何台もつないでいると「どのディスクが今忙しいのか」を一目で比べられません。
StorageMonitor は接続中の全ディスクをカード (または表) で並べ、負荷・転送速度・空き容量をリアルタイムに表示します。

## 目次

- [主な機能](#主な機能)
- [動作環境](#動作環境)
- [ダウンロードとインストール (exe の場所)](#ダウンロードとインストール-exe-の場所)
- [使い方](#使い方)
  - [起動と終了](#起動と終了)
  - [画面の構成](#画面の構成)
  - [タイル表示](#タイル表示)
  - [一覧表示](#一覧表示)
  - [表示されている数値の意味](#表示されている数値の意味)
  - [色の意味](#色の意味)
  - [ディスクの種類バッジ](#ディスクの種類バッジ)
  - [RAM ディスク・仮想ドライブ](#ram-ディスク仮想ドライブ)
  - [メモ](#メモ)
  - [更新間隔・常に手前に表示](#更新間隔常に手前に表示)
  - [デスクトップにショートカットを作る](#デスクトップにショートカットを作る)
- [設定ファイルとアンインストール](#設定ファイルとアンインストール)
- [制限事項](#制限事項)
- [トラブルシューティング](#トラブルシューティング)
- [ソースからビルドする](#ソースからビルドする)
- [しくみ・ファイル構成](#しくみファイル構成)
- [ライセンス](#ライセンス)

## 主な機能

- 全物理ディスクを **1 画面に一括表示** (タイル表示 / 一覧表示を切り替え)
- ディスクごとに **アクティブ時間・読み取り/書き込み速度・IOPS・応答時間・キュー長** をリアルタイム表示
- 直近 **60 秒の履歴グラフ** (アクティブ時間、読み取り/書き込みの転送速度)
- ドライブごとの **空き容量と使用率バー**
- **NVMe SSD / SSD / HDD / SDカード / USBメモリ / RAMディスク / 仮想ドライブ** を自動判定して色分け (手動で変更も可)
- タスクマネージャーに出ない **RAM ディスク (ImDisk など) や仮想ドライブも読み書き量を計測**
- ディスクごとに **メモ** を書ける (USB を挿し直しても保持)
- 負荷に応じた色 (緑 → 黄 → 赤) で高負荷のディスクがすぐ分かる
- USB ドライブの **抜き差しを自動検出**
- 全ディスク合計の読み取り / 書き込み速度を表示
- 更新間隔 0.5 / 1 / 2 秒、常に手前に表示
- インストール不要・**管理者権限不要**・OS の表示言語に依存しない

## 動作環境

| 項目 | 要件 |
|---|---|
| OS | Windows 10 / Windows 11 (64 ビット) |
| ランタイム | [.NET 10 デスクトップ ランタイム (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) |
| 権限 | 一般ユーザーで動作 (管理者権限は不要) |

> .NET 10 デスクトップ ランタイムが入っていない場合、初回起動時に Windows がダウンロードページを案内します。
> 「.NET Desktop Runtime 10.x — Windows x64」をインストールしてください。

## ダウンロードとインストール (exe の場所)

### exe の場所

| 入手方法 | 場所 |
|---|---|
| **最新版を直接ダウンロード** | <https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases/latest/download/StorageMonitor.exe> |
| リリースページから | [Releases](https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases/latest) → 「**Assets**」→ `StorageMonitor.exe` |
| ソースから自分でビルドした場合 | `publish\StorageMonitor.exe` ([ソースからビルドする](#ソースからビルドする) 参照) |

> GitHub のリポジトリのファイル一覧 (Code タブ) には exe は含まれていません。Releases ページから取得してください。

### インストール手順

1. 上の **直接ダウンロード** のリンクから `StorageMonitor.exe` (約 650 KB) をダウンロードする
2. 好きなフォルダ (例: `C:\Tools\StorageMonitor\`) に置く
3. `StorageMonitor.exe` をダブルクリックして起動する

インストーラーはありません。exe 1 つで動作します。

> **SmartScreen の警告について**
> 署名のない exe のため、初回起動時に「Windows によって PC が保護されました」と表示されることがあります。
> 「詳細情報」→「実行」で起動できます。ブラウザーがダウンロードを警告した場合は「保持」を選んでください。

> **置き場所の注意**
> USB 接続のドライブに exe を置くと、そのドライブを外したときに起動できなくなります。内蔵ドライブ (C: など) に置くのがおすすめです。

## 使い方

### 起動と終了

- `StorageMonitor.exe` をダブルクリックすると起動し、すぐに計測が始まります (最初の値が出るまで約 1 秒)。
- ウィンドウを閉じると終了します。常駐はしません。
- ウィンドウの大きさは自由に変えられます。タイル表示では幅に合わせて列数が自動で変わります。

### 画面の構成

```
┌─────────────────────────────────────────────────────────────────────┐
│ ストレージモニター │ 合計 読み取り 41 MB/s 書き込み 48 MB/s │ [タイル|一覧] 更新間隔 [0.5|1|2秒] □常に手前に表示 │ ← ヘッダー
├─────────────────────────────────────────────────────────────────────┤
│  ┌ディスク 0┐ ┌ディスク 1┐ ┌ディスク 2┐                                 │
│  │          │ │          │ │          │   ← ディスクごとのカード          │
│  └──────────┘ └──────────┘ └──────────┘     (一覧表示では 1 行ずつ)      │
├─────────────────────────────────────────────────────────────────────┤
│ 7 台のディスク · 高負荷 1 台 · 最終更新 16:45:34                       │ ← ステータスバー
└─────────────────────────────────────────────────────────────────────┘
```

| 場所 | 内容 |
|---|---|
| ヘッダー左 | 全ディスク合計の読み取り速度 (青) / 書き込み速度 (橙) |
| ヘッダー右 | 表示切り替え・更新間隔・常に手前に表示 |
| 本体 | ディスクごとの情報 (ディスク番号順) |
| ステータスバー | 検出したディスクの台数、アクティブ時間 90% 以上の「高負荷」台数、最終更新時刻 |

### タイル表示

既定の表示です。1 台のディスクにつき 1 枚のカードを表示します。

カードの中身 (上から順に):

1. **種類バッジ** (NVMe SSD / SSD / HDD など) + **ディスク名** (例: `ディスク 2 (E:)`) + **メモ**
2. 機種名 · 接続方式 (NVMe / USB / SATA など) · 容量
3. 右上の大きな数字: **アクティブ時間 (%)**
4. **アクティブ時間グラフ** (直近 60 秒、縦軸 0〜100%)
5. **転送速度グラフ** (直近 60 秒、青 = 読み取り、橙 = 書き込み)。左上の数値はグラフの縦軸の最大値で、データに合わせて自動で変わります
6. **読み取り / 書き込み / IOPS / 応答時間 / キュー長** の現在値
7. **ボリューム**: ドライブ文字・ボリュームラベル・空き容量 / 総容量と使用率バー (1 つのディスクに複数パーティションがあれば全て表示)

カード上端の色帯と枠線の色は、ディスクの種類を表します ([ディスクの種類バッジ](#ディスクの種類バッジ) 参照)。

### 一覧表示

ヘッダーの「**一覧**」をクリックすると、全ディスクを 1 行ずつの表で表示します。台数が多いときや、数値を縦に並べて比べたいときに便利です。

![一覧表示](docs/screenshot-list.png)

| 列 | 内容 |
|---|---|
| ディスク | 種類バッジ・ディスク名・メモ / 機種名・接続方式・容量 |
| アクティブ時間 | バーと % |
| 転送速度 (60 秒) | 読み取り / 書き込みの小さな履歴グラフ |
| 読み取り / 書き込み | 現在の転送速度 |
| IOPS / 応答時間 / キュー長 | 現在値 |
| ボリューム | 空き容量と使用率バー |

行の左端の色はディスクの種類を表します。ウィンドウ幅が足りないときは横スクロールできます。

### 表示されている数値の意味

| 項目 | 意味 | 目安 |
|---|---|---|
| **アクティブ時間** | ディスクが読み書きの処理をしていた時間の割合。タスクマネージャーの「アクティブな時間」と同じ値 | 100% に張り付いていると、そのディスクが処理の詰まり (ボトルネック) になっている |
| **読み取り / 書き込み** | 1 秒あたりに読み書きしたデータ量 (KB/s, MB/s, GB/s。1 KB = 1024 バイト) | — |
| **IOPS** | 1 秒あたりの読み書きの回数 (読み取り + 書き込み) | 小さいファイルを大量に扱うと増える |
| **応答時間** | 1 回の読み書きにかかった平均時間 | SSD は通常 1 ms 未満、HDD は数〜十数 ms。数十〜数百 ms はかなり混雑している |
| **キュー長** | 処理待ちになっている読み書き要求の平均数 | 1 を大きく超え続けるなら処理が追いついていない |
| **空き / 総容量** | ボリュームの空き容量と全体容量 (1 GB = 1024³ バイト) | 5 秒ごとに更新 |

### 色の意味

| 対象 | 色 | 条件 |
|---|---|---|
| アクティブ時間の数字・バー | 緑 | 50% 未満 |
| | 黄 | 50% 以上 90% 未満 |
| | 赤 | 90% 以上 (ステータスバーの「高負荷」に数えられる) |
| 転送速度 | 青 | 読み取り |
| | 橙 | 書き込み |
| 空き容量バー | 青 | 使用率 90% 未満 |
| | 赤 | 使用率 90% 以上 (空き容量が少ない) |

### ディスクの種類バッジ

ディスク名の左のバッジと、カードの色帯・枠線 (一覧表示では行の左端) の色で種類が分かります。

| バッジ | 色 |
|---|---|
| NVMe SSD | 紫 |
| SSD | 藍 |
| HDD | 茶 |
| SDカード | ピンク |
| USBメモリ | 緑 |
| RAMディスク | シアン |
| 仮想ドライブ | 青灰 |
| 不明 | 灰 |

**自動判定のしかた**: 接続方式 (NVMe / SD など)、Windows が報告する媒体の種類 (SSD / HDD)、リムーバブルかどうか、機種名に含まれる語 (`FLASH DRIVE`, `SDXC`, `CARD READER` など) から推定します。RAMディスク / 仮想ドライブはドライブの実体 (デバイス名に `ImDisk` や `Ram` を含むか) で判定します。

**種類を手動で変える**:

1. ディスク名の左の **バッジをクリック** (右クリックでも可)
2. メニューから正しい種類を選ぶ
3. 自動判定に戻したいときは、同じメニューの「**自動判定 (…)**」を選ぶ

USB カードリーダー経由の SD カードや、一部の USB 外付け SSD は自動判定が外れることがあります。そのときは手動で設定してください。設定は保存され、次回起動時も保持されます。

### RAM ディスク・仮想ドライブ

ImDisk などで作った **RAM ディスク** や、暗号化・圧縮ソフトなどが作る **仮想ドライブ** は、Windows のディスク計測 (パフォーマンスカウンター) の対象外のため、タスクマネージャーには表示されません。
StorageMonitor はこれらを自動で見つけ、物理ディスクの後ろに「**ボリューム (R:)**」のような名前で表示します。

![RAM ディスクの表示](docs/screenshot-ramdisk.png)

| 項目 | RAM ディスク・仮想ドライブでの表示 |
|---|---|
| 読み取り / 書き込み / IOPS / 転送速度グラフ | ◯ 計測できる |
| 空き容量 | ◯ 表示できる |
| アクティブ時間・応答時間・キュー長 | ✕ 計測できないので「—」と表示 (アクティブ時間グラフの代わりに説明を表示) |

- 計測は Windows のファイルシステム統計 (`FSCTL_FILESYSTEM_GET_STATISTICS`) を使っており、**管理者権限は不要** です。
- 数えるのは、ファイルシステムからドライブ本体まで届いた読み書きです。**Windows のファイルキャッシュから返された読み取りは数えません** (物理ディスクの計測と同じ考え方)。そのため、同じファイルを繰り返し読んでいるときは読み取りが 0 に近く表示されます。
- 仮想ドライブの読み書きは、元になっている物理ディスク側にも表示されることがあります (二重に見える)。ヘッダーの「合計」には物理ディスクの分だけを数えています。

### メモ

ディスク名の右にある「*メモを追加…*」をクリックすると、そのディスクに短いメモ (最大 80 文字) を書けます。

1. 「メモを追加…」をクリックする (マウスを乗せると枠が出ます)
2. メモを入力する (例: `動画素材用`、`バックアップ (RAID1)`、`取り外し注意`)
3. **Enter** または **Esc** で確定 (他の場所をクリックしても OK)

- 入力した内容は自動で保存されます (保存ボタンはありません)
- 消したいときは文字を全部削除するだけです
- メモは **ディスク番号ではなく物理ディスクの識別子 (シリアル番号など)** に紐づけて保存されます。USB ドライブを別のポートに挿し直してディスク番号やドライブ文字が変わっても、メモはそのディスクに付いたままです

### 更新間隔・常に手前に表示

| 設定 | 説明 |
|---|---|
| 更新間隔 **0.5秒 / 1秒 / 2秒** | 計測の間隔。短いほど細かい変化が見えます。変更すると履歴グラフはリセットされます (グラフは常に直近 60 秒分) |
| **常に手前に表示** | チェックすると他のウィンドウより手前に表示され続けます。コピー作業を監視しながら別の作業をするときに便利です |

> この 2 つと表示モード (タイル / 一覧) は保存されず、起動するたびに既定値 (タイル・1 秒・オフ) に戻ります。

### デスクトップにショートカットを作る

- エクスプローラーで `StorageMonitor.exe` を右クリック →「その他のオプションを確認」→「送る」→「デスクトップ (ショートカットを作成)」

または PowerShell で (パスは exe の置き場所に合わせて変更):

```powershell
$s = (New-Object -ComObject WScript.Shell).CreateShortcut("$([Environment]::GetFolderPath('Desktop'))\ストレージモニター.lnk")
$s.TargetPath = "C:\Tools\StorageMonitor\StorageMonitor.exe"
$s.Save()
```

スタートメニューやタスクバーにピン留めすることもできます (起動中にタスクバーのアイコンを右クリック →「タスク バーにピン留めする」)。

## 設定ファイルとアンインストール

メモと種類の手動設定は次のファイルに保存されます。exe の場所を移動しても引き継がれます。

```
%APPDATA%\StorageMonitor\settings.json
```

**アンインストール**: `StorageMonitor.exe` (と作成したショートカット) を削除し、必要なら上記の `%APPDATA%\StorageMonitor` フォルダも削除してください。レジストリは使っていません。

## 制限事項

- RAM ディスク・仮想ドライブは **読み書き量のみ** 計測できます (アクティブ時間・応答時間・キュー長は不可)。キャッシュを経由しない読み取り (一部のアプリが使う方式) は計上されない場合があります。詳しくは [RAM ディスク・仮想ドライブ](#ram-ディスク仮想ドライブ) を参照。
- ファイルシステム統計に対応していないドライブ (一部の特殊なファイルシステム) は表示されません。
- 1 台のディスクに複数のパーティションがある場合、アクティブ時間や転送速度はディスク全体の合計値です。
- ネットワークドライブは対象外です。
- 種類の自動判定は推定です。外れた場合は手動で変更してください。

## トラブルシューティング

| 症状 | 対処 |
|---|---|
| 起動しない / 「.NET が必要」と出る | [.NET 10 デスクトップ ランタイム (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) をインストールする |
| 「Windows によって PC が保護されました」と出る | 「詳細情報」→「実行」 |
| ディスクが 1 台も表示されない | ディスクのパフォーマンスカウンターが無効になっている可能性があります。管理者のコマンドプロンプトで `lodctr /R` を実行して再起動してください |
| 機種名や種類が表示されない | WMI (Windows Management Instrumentation) サービスが停止していないか確認してください。数値の計測には影響しません |
| 挿した USB ドライブが出てこない | ドライブ文字が割り当てられると数秒以内に追加されます。出ない場合はアプリを再起動してください |
| ステータスバーに「エラー: …」と出る | アプリを再起動してください。続く場合はメッセージを添えて Issue で報告してください |

## ソースからビルドする

[.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) が必要です。

```powershell
git clone https://github.com/iwa-kasoutuuuuuka/StorageMonitor.git
cd StorageMonitor\StorageMonitor

# そのまま起動
dotnet run

# 配布用の exe を 1 ファイルで作る → ..\publish\StorageMonitor.exe に出力
dotnet publish -c Release -p:PublishSingleFile=true -o ..\publish
```

ビルドした exe は、クローンしたフォルダ直下の **`publish\StorageMonitor.exe`** にできます (`publish\` は Git の管理対象外)。

### 診断用オプション

画面を PNG に保存して終了するオプションです (README のスクリーンショットもこれで作っています)。

```powershell
StorageMonitor.exe --snapshot out.png        # 起動 8 秒後にタイル表示を保存して終了
StorageMonitor.exe --snapshot out.png list   # 一覧表示で保存
```

## しくみ・ファイル構成

- 計測には Windows のパフォーマンスカウンター `\PhysicalDisk(*)\…` を **PDH API** で使っています。カウンター名を英語名 (`PdhAddEnglishCounter`) で指定しているので、日本語版 Windows でも英語版でも同じように動作します。
- アクティブ時間は `100 − % Idle Time` で、タスクマネージャーと同じ計算です。
- パフォーマンスカウンターのないドライブ (RAM ディスクなど) は、ルートフォルダのハンドルに `FSCTL_FILESYSTEM_GET_STATISTICS` を送ってファイルシステムの読み書き統計を取り、前回との差から速度を計算しています (32 ビットカウンターの桁あふれも補正)。
- 機種名・接続方式・種類は WMI (`root\Microsoft\Windows\Storage` の `MSFT_Disk` / `MSFT_PhysicalDisk`、`Win32_DiskDrive`) から取得しています。
- 計測と WMI 問い合わせは別スレッドで行い、画面はデータバインディングで更新しています。グラフは WPF の `OnRender` で直接描画しているため軽量です。

```
StorageMonitor/
├─ README.md
├─ LICENSE                   MIT ライセンス
├─ docs/                     スクリーンショット
├─ publish/                  ビルドした exe の出力先 (Git 管理外)
└─ StorageMonitor/
   ├─ StorageMonitor.csproj  プロジェクト (.NET 10 / WPF)
   ├─ app.manifest           DPI 対応・権限 (asInvoker)
   ├─ App.xaml(.cs)          色・スタイル定義
   ├─ MainWindow.xaml(.cs)   画面と計測ループ、メモ・種類メニューの処理
   ├─ PdhDiskReader.cs       PDH でディスクカウンターを取得
   ├─ VolumeStatsReader.cs   RAM ディスク・仮想ドライブをファイルシステム統計で計測
   ├─ DiskMetadata.cs        機種・接続方式・種類の判定、空き容量の取得
   ├─ DiskSettings.cs        メモ・種類の保存 (settings.json)、種類ごとの色
   ├─ HistoryGraph.cs        60 秒分の履歴バッファと軽量グラフ
   ├─ ViewModels.cs          画面表示用データ
   ├─ Format.cs              数値の表示形式 (MB/s, GB, ms)
   └─ Assets/                アイコン (app.ico, icon.png)
```

## ライセンス

[MIT License](LICENSE) © 2026 iwa-kasoutuuuuuka

個人・商用を問わず、無償で使用・複製・改変・再配布できます。再配布する際は著作権表示とライセンス文 (`LICENSE`) を含めてください。本ソフトウェアは無保証で提供されます。

---

<a id="english"></a>

# English

The Performance tab of the Windows 11 Task Manager shows one disk at a time, so with several USB drives connected you cannot tell at a glance which disk is busy right now.
StorageMonitor lays out every connected disk as cards (or table rows) and shows load, transfer rate and free space in real time.

*(The app's UI is in Japanese. The English labels used below are followed by the Japanese text shown on screen.)*

## Contents

- [Features](#features)
- [Requirements](#requirements)
- [Download and install (where the exe is)](#download-and-install-where-the-exe-is)
- [Usage](#usage)
  - [Start and exit](#start-and-exit)
  - [Screen layout](#screen-layout)
  - [Tile view](#tile-view)
  - [List view](#list-view)
  - [What the numbers mean](#what-the-numbers-mean)
  - [Colors](#colors)
  - [Disk type badges](#disk-type-badges)
  - [RAM disks and virtual drives](#ram-disks-and-virtual-drives)
  - [Memos](#memos)
  - [Update interval and always on top](#update-interval-and-always-on-top)
  - [Desktop shortcut](#desktop-shortcut)
- [Settings file and uninstall](#settings-file-and-uninstall)
- [Limitations](#limitations)
- [Troubleshooting](#troubleshooting)
- [Building from source](#building-from-source)
- [How it works / file layout](#how-it-works--file-layout)
- [License](#license)

## Features

- Shows **all physical disks on one screen** (switch between tile view and list view)
- Real-time **active time, read/write rate, IOPS, response time and queue length** per disk
- **60-second history graphs** (active time, read/write throughput)
- **Free space and usage bar** for each drive letter
- Automatically detects and color-codes **NVMe SSD / SSD / HDD / SD card / USB flash / RAM disk / virtual drive** (can be changed manually)
- **Measures read/write activity of RAM disks (ImDisk etc.) and virtual drives**, which Task Manager does not show
- A **memo** per disk (kept even if a USB drive is re-plugged)
- Load-based colors (green → amber → red) make busy disks stand out
- **Detects USB drives being plugged/unplugged** automatically
- Total read/write rate across all disks
- Update interval 0.5 / 1 / 2 s, always-on-top option
- No installer, **no administrator rights needed**, works with any Windows display language

## Requirements

| Item | Requirement |
|---|---|
| OS | Windows 10 / Windows 11 (64-bit) |
| Runtime | [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) |
| Privileges | Runs as a normal user (no admin required) |

> If the .NET 10 Desktop Runtime is missing, Windows points you to the download page on first launch.
> Install ".NET Desktop Runtime 10.x — Windows x64".

## Download and install (where the exe is)

### Where to get the exe

| Source | Location |
|---|---|
| **Direct download (latest)** | <https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases/latest/download/StorageMonitor.exe> |
| Release page | [Releases](https://github.com/iwa-kasoutuuuuuka/StorageMonitor/releases/latest) → "**Assets**" → `StorageMonitor.exe` |
| Built from source yourself | `publish\StorageMonitor.exe` (see [Building from source](#building-from-source)) |

> The exe is not part of the repository's file list (Code tab). Get it from the Releases page.

### Install steps

1. Download `StorageMonitor.exe` (about 650 KB) from the **direct download** link above
2. Put it in any folder (e.g. `C:\Tools\StorageMonitor\`)
3. Double-click `StorageMonitor.exe`

There is no installer — the single exe is all you need.

> **SmartScreen warning**
> The exe is not code-signed, so Windows may show "Windows protected your PC" on first launch.
> Click "More info" → "Run anyway". If your browser warns about the download, choose "Keep".

> **Where to put it**
> If you place the exe on a USB drive, it cannot start once that drive is removed. An internal drive (such as C:) is recommended.

## Usage

### Start and exit

- Double-click `StorageMonitor.exe`; measuring starts immediately (first values appear after about 1 s).
- Close the window to exit. Nothing keeps running in the background.
- The window can be resized freely. In tile view the number of columns follows the window width.

### Screen layout

```
┌─────────────────────────────────────────────────────────────────────┐
│ StorageMonitor │ Total read 41 MB/s  write 48 MB/s │ [Tile|List] Interval [0.5|1|2 s] □Always on top │ ← header
├─────────────────────────────────────────────────────────────────────┤
│  ┌ Disk 0 ┐ ┌ Disk 1 ┐ ┌ Disk 2 ┐                                    │
│  │        │ │        │ │        │   ← one card per disk               │
│  └────────┘ └────────┘ └────────┘     (one row per disk in list view) │
├─────────────────────────────────────────────────────────────────────┤
│ 7 disks · 1 busy · last update 16:45:34                               │ ← status bar
└─────────────────────────────────────────────────────────────────────┘
```

| Area | Contents |
|---|---|
| Header, left | Total read rate (blue) / write rate (orange) across all disks |
| Header, right | View switch (タイル / 一覧), update interval (更新間隔), always on top (常に手前に表示) |
| Body | Per-disk information, in disk-number order |
| Status bar | Number of disks, number of "busy" disks (active time ≥ 90%, 高負荷), last update time |

### Tile view

The default view: one card per disk.

Card contents, top to bottom:

1. **Type badge** (NVMe SSD / SSD / HDD …) + **disk name** (e.g. `ディスク 2 (E:)` = Disk 2) + **memo**
2. Model · bus (NVMe / USB / SATA …) · capacity
3. Large number at top right: **active time (%)**
4. **Active time graph** (last 60 s, 0–100%)
5. **Throughput graph** (last 60 s, blue = read, orange = write). The number at the top left is the graph's current scale and adjusts automatically
6. Current **read / write / IOPS / response time / queue length**
7. **Volumes**: drive letter, label, free / total space and usage bar (all partitions of the disk are listed)

The colored strip on top of the card and its border show the disk type (see [Disk type badges](#disk-type-badges)).

### List view

Click "**一覧**" (List) in the header to show every disk as one table row. Handy with many disks or when comparing numbers in columns.

![List view](docs/screenshot-list.png)

| Column | Contents |
|---|---|
| Disk | Type badge, disk name, memo / model, bus, capacity |
| Active time | Bar and % |
| Throughput (60 s) | Small read/write history graph |
| Read / Write | Current transfer rate |
| IOPS / Response / Queue | Current values |
| Volumes | Free space and usage bar |

The colored left edge of each row shows the disk type. Scroll horizontally if the window is too narrow.

### What the numbers mean

| Item | Meaning | Rule of thumb |
|---|---|---|
| **Active time** | Percentage of time the disk was busy servicing reads/writes. Same value as Task Manager's "Active time" | Stuck at 100% means this disk is the bottleneck |
| **Read / Write** | Data read/written per second (KB/s, MB/s, GB/s; 1 KB = 1024 bytes) | — |
| **IOPS** | Read + write operations per second | Rises when many small files are handled |
| **Response time** | Average time per read/write | SSDs are usually under 1 ms, HDDs several to ~15 ms. Tens to hundreds of ms means heavy congestion |
| **Queue length** | Average number of requests waiting | Staying well above 1 means the disk can't keep up |
| **Free / total** | Free and total space of the volume (1 GB = 1024³ bytes) | Refreshed every 5 s |

### Colors

| Element | Color | Condition |
|---|---|---|
| Active time number / bar | Green | below 50% |
| | Amber | 50% to below 90% |
| | Red | 90% or more (counted as "busy" in the status bar) |
| Throughput | Blue | Read |
| | Orange | Write |
| Free space bar | Blue | Less than 90% used |
| | Red | 90% or more used (low free space) |

### Disk type badges

The badge left of the disk name and the card's strip/border (row edge in list view) show the type.

| Badge (on screen) | Meaning | Color |
|---|---|---|
| NVMe SSD | NVMe SSD | Purple |
| SSD | SATA/other SSD | Indigo |
| HDD | Hard disk | Brown |
| SDカード | SD card | Pink |
| USBメモリ | USB flash drive | Green |
| RAMディスク | RAM disk | Cyan |
| 仮想ドライブ | Virtual drive | Blue grey |
| 不明 | Unknown | Grey |

**How detection works**: the type is inferred from the bus (NVMe / SD …), the media type reported by Windows (SSD / HDD), whether the disk is removable, and words in the model name (`FLASH DRIVE`, `SDXC`, `CARD READER` …). RAM disks / virtual drives are identified by their underlying device (device name containing `ImDisk` or `Ram`).

**Changing the type manually**:

1. **Click the badge** left of the disk name (right-click also works)
2. Pick the correct type from the menu
3. To go back to automatic detection, choose "**自動判定 (…)**" (Auto-detect) in the same menu

SD cards behind USB card readers and some external USB SSDs may be misdetected; set them manually. The choice is saved and kept across restarts.

### RAM disks and virtual drives

**RAM disks** created with ImDisk etc. and **virtual drives** created by encryption/compression software are not covered by Windows' disk performance counters, so Task Manager does not show them.
StorageMonitor finds them automatically and lists them after the physical disks with a name like "**ボリューム (R:)**" (Volume R:).

![RAM disk](docs/screenshot-ramdisk.png)

| Item | For RAM disks / virtual drives |
|---|---|
| Read / write / IOPS / throughput graph | ✓ Measured |
| Free space | ✓ Shown |
| Active time, response time, queue length | ✗ Not measurable, shown as "—" (an explanation replaces the active time graph) |

- Measurement uses the Windows file-system statistics (`FSCTL_FILESYSTEM_GET_STATISTICS`) and **does not need admin rights**.
- It counts reads/writes that pass from the file system down to the drive. **Reads served from the Windows file cache are not counted** (the same idea as physical-disk counters), so repeatedly reading the same file shows reads near 0.
- Activity on a virtual drive may also appear on the physical disk that backs it (looks doubled). The header "total" only counts physical disks.

### Memos

Click "*メモを追加…*" (Add memo…) to the right of the disk name to write a short memo (up to 80 characters) for that disk.

1. Click "メモを追加…" (a frame appears on hover)
2. Type the memo (e.g. `video assets`, `backup (RAID1)`, `do not unplug`)
3. Press **Enter** or **Esc** to finish (clicking elsewhere also works)

- Memos are saved automatically (there is no save button)
- To remove a memo, just delete all its text
- Memos are tied to the **physical disk's identity (serial number etc.), not the disk number**. If you re-plug a USB drive into another port and its disk number or drive letter changes, the memo stays with that disk

### Update interval and always on top

| Setting | Description |
|---|---|
| 更新間隔 (Interval) **0.5秒 / 1秒 / 2秒** | Sampling interval. Shorter shows finer changes. Changing it resets the history graphs (graphs always cover the last 60 s) |
| **常に手前に表示** (Always on top) | Keeps the window above other windows — useful for watching a copy while doing something else |

> These two settings and the view mode (tile / list) are not saved; every launch starts with the defaults (tile, 1 s, off).

### Desktop shortcut

- In Explorer, right-click `StorageMonitor.exe` → "Show more options" → "Send to" → "Desktop (create shortcut)"

Or in PowerShell (change the path to where you put the exe):

```powershell
$s = (New-Object -ComObject WScript.Shell).CreateShortcut("$([Environment]::GetFolderPath('Desktop'))\StorageMonitor.lnk")
$s.TargetPath = "C:\Tools\StorageMonitor\StorageMonitor.exe"
$s.Save()
```

You can also pin it to Start or the taskbar (while it runs, right-click its taskbar icon → "Pin to taskbar").

## Settings file and uninstall

Memos and manual type choices are stored in the file below. They are kept even if you move the exe.

```
%APPDATA%\StorageMonitor\settings.json
```

**Uninstall**: delete `StorageMonitor.exe` (and any shortcut you made), and optionally the `%APPDATA%\StorageMonitor` folder. The registry is not used.

## Limitations

- RAM disks and virtual drives only report **read/write activity** (no active time, response time or queue length). Non-cached reads (used by some applications) may not be counted. See [RAM disks and virtual drives](#ram-disks-and-virtual-drives).
- Drives whose file system does not support these statistics (some special file systems) are not shown.
- If a disk has several partitions, active time and throughput are totals for the whole disk.
- Network drives are not supported.
- Type detection is a best guess. Change it manually if it is wrong.

## Troubleshooting

| Symptom | Fix |
|---|---|
| Does not start / ".NET is required" | Install the [.NET 10 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/10.0) |
| "Windows protected your PC" | "More info" → "Run anyway" |
| No disks shown at all | Disk performance counters may be disabled. Run `lodctr /R` in an elevated command prompt and restart |
| Model or type not shown | Check that the WMI (Windows Management Instrumentation) service is running. Measurements are not affected |
| A newly plugged USB drive does not appear | It is added within a few seconds once it has a drive letter. If not, restart the app |
| Status bar shows "エラー: …" (Error) | Restart the app. If it persists, open an Issue with the message |

## Building from source

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
git clone https://github.com/iwa-kasoutuuuuuka/StorageMonitor.git
cd StorageMonitor\StorageMonitor

# Run directly
dotnet run

# Build a single-file exe for distribution → written to ..\publish\StorageMonitor.exe
dotnet publish -c Release -p:PublishSingleFile=true -o ..\publish
```

The built exe ends up in **`publish\StorageMonitor.exe`** directly under the cloned folder (`publish\` is ignored by Git).

### Diagnostic option

Saves the window to a PNG and exits (used for the screenshots in this README).

```powershell
StorageMonitor.exe --snapshot out.png        # save tile view 8 s after start, then exit
StorageMonitor.exe --snapshot out.png list   # save list view
```

## How it works / file layout

- Measurements use the Windows performance counters `\PhysicalDisk(*)\…` through the **PDH API**. Counters are added by their English names (`PdhAddEnglishCounter`), so it works the same on any Windows display language.
- Active time is `100 − % Idle Time`, the same calculation as Task Manager.
- For drives without performance counters (RAM disks etc.), it sends `FSCTL_FILESYSTEM_GET_STATISTICS` to a handle of the drive's root folder and computes rates from the difference to the previous sample (32-bit counter wraparound is handled).
- Model, bus and type come from WMI (`MSFT_Disk` / `MSFT_PhysicalDisk` in `root\Microsoft\Windows\Storage`, and `Win32_DiskDrive`).
- Sampling and WMI queries run on background threads; the UI updates through data binding. Graphs are drawn directly in WPF `OnRender`, so they are lightweight.

```
StorageMonitor/
├─ README.md
├─ LICENSE                   MIT License
├─ docs/                     Screenshots
├─ publish/                  Output folder of a local build (not in Git)
└─ StorageMonitor/
   ├─ StorageMonitor.csproj  Project (.NET 10 / WPF)
   ├─ app.manifest           DPI awareness, privileges (asInvoker)
   ├─ App.xaml(.cs)          Colors and styles
   ├─ MainWindow.xaml(.cs)   UI, sampling loop, memo and type menu handling
   ├─ PdhDiskReader.cs       Reads disk counters via PDH
   ├─ VolumeStatsReader.cs   Measures RAM disks / virtual drives via file-system statistics
   ├─ DiskMetadata.cs        Model / bus / type detection, free space
   ├─ DiskSettings.cs        Memo and type storage (settings.json), type colors
   ├─ HistoryGraph.cs        60-second history buffer and lightweight graph
   ├─ ViewModels.cs          View data
   ├─ Format.cs              Number formatting (MB/s, GB, ms)
   └─ Assets/                Icons (app.ico, icon.png)
```

## License

[MIT License](LICENSE) © 2026 iwa-kasoutuuuuuka

Free to use, copy, modify and redistribute, for personal or commercial use. Include the copyright notice and the license text (`LICENSE`) when redistributing. The software is provided without warranty.
