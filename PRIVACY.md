# AstroCursorLock — プライバシー / Privacy

対象は Windows アプリ本体です。起動中は、最前面のプロセスを判別します。ゲームが前面の間は Windows のマウスフックを使い、カーソル座標とゲーム画面の位置を一時的に照合します。ショートカットの検出は Windows に任せ、キー入力は記録しません。

画面の撮影、操作履歴の保存、アカウント登録、広告、解析、外部への通信やデータ共有はありません。設定はアプリの終了時に破棄されます。通知アイコンを右クリックして「終了」すると監視も停止します。ダウンロードページやお問い合わせ先には [GitHub のプライバシー規約](https://docs.github.com/site-policy/privacy-policies/github-general-privacy-statement) が適用されます。

The Windows app checks the foreground process. While the game is active it uses a Windows mouse hook to compare pointer coordinates with the game window in memory. Windows handles the shortcut. The app does not record keystrokes, capture screens, log activity, collect or share personal data, or use network connections, accounts, analytics or ads. Settings are discarded on exit. Choose Exit from the tray menu to stop monitoring. GitHub’s own privacy policy applies to downloads and support pages.

[お問い合わせ / Contact](https://github.com/tanabe1478/AstroCursorLock/issues) — 公開のため個人情報は書かないでください。Please do not post personal information.
