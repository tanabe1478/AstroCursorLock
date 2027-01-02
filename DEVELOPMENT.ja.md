# AstroCursorLock 開発ガイド

[English](DEVELOPMENT.md) · **日本語** · [使い方](README.ja.md)

## ソースから作る場合

.NET Framework 4.x の C# コンパイラを使用します。起動中のツールを終了し、`build.cmd` を実行してください。Python は検証時のみ必要です。

- `python status.py`：ゲーム起動中、ツールを一度終了した状態で実行。状態の切り替えと終了を確認します。
- `python verify.py`：左にサブ画面、メインが 2560×1440 の専用座標テスト。**実際にマウスが動きます**。プレイ中は実行せず、ゲームのメニューでマウスを離してください。コマンドプロンプトで `timeout /t 5 & python verify.py` を実行し、5秒以内にゲームに戻ります。

## 仕組み

`Astro-Win64-Shipping.exe` のメインウィンドウが最前面かを約15ミリ秒間隔で判定します。通常の `ClipCursor` による制限が維持されなかったため、ゲームが前面のときに Windows の低レベルマウスフック（WH_MOUSE_LL）を登録します。移動イベントについて、範囲外の座標をゲームの表示領域の端に補正します。クリックとホイールはそのまま通します。座標の定期確認でも外れを補正します。ゲーム内オーバーレイは別アプリと認識されない場合があります。

## ファイルの照合

配布ページから `SHA256SUMS.txt` を開き、ダウンロード先で PowerShell の `Get-FileHash .\AstroCursorLock.exe` を実行して値を比較します。大文字・小文字は区別しません。これはファイルの一致を調べる方法であり、発行者の証明ではありません。

## Windows 配布

`build.cmd` → `dist/AstroCursorLock.exe`。ゲームと既存の常駐版を閉じて `python ui_test.py` で設定画面、日英切替、一時停止、再開、終了を検証します。GitHub Actions は main と PR で UI 検証・MSIX 作成まで行い、`v` で始まるリリースタグの push のみで同じジョブの exe と SHA-256 を配布します。公開用の署名はありません。

### Microsoft Store 提出前

1. [Partner Center](https://partner.microsoft.com/dashboard/windows/overview) で本人確認、登録と製品名の予約を行います。アカウント・登録経路ごとの費用と契約条件は画面で確認してください。
2. `pwsh -File store/pack.ps1` は Windows SDK の MakeAppx を使用し仮 ID の `dist/preview.msix` を作ります。**未署名であり、配布・提出用ではありません。**
3. 製品 ID 画面の Name、Publisher、PublisherDisplayName をそのまま指定して `./store/pack.ps1 -Name '...' -Publisher '...' -PublisherDisplayName '...'` を実行し、`dist/AstroCursorLock.msix` を作成。バージョン末尾は 0 です。秘密鍵は不要です。
4. Store の非公開テスト配布で起動・ゲーム内操作・Alt+Tab・通知領域・終了・アンインストールを確認。スクリーンショット、説明、年齢区分、プライバシー URL、サポート URL を用意し、審査結果を確認してから一般公開します。

Privacy URL: https://github.com/tanabe1478/AstroCursorLock/blob/main/PRIVACY.md

審査向け説明案：The runFullTrust capability is required for a standard Win32 desktop tray utility that checks the foreground window and constrains mouse movement via WH_MOUSE_LL while the Steam game is active. No elevation, injection, input recording or network access. Exit via tray menu. This is an independent utility, not an official game product.

MSIX 版は Store の受領要件に合わせ Windows 10 バージョン 1809（ビルド 17763）以降を対象とします。単体 exe の対応条件とは異なります。
