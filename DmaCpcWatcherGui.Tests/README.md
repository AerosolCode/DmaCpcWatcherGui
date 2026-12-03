# DmaCpcWatcherGui.Tests：機器なしの確認用テスト

NI-DAQ・CPC につながずに、走査の終わりの HV の止め方（HvShutdown）を確かめる。

## 実行

```
cd DmaCpcWatcherGui.Tests
dotnet run -c Release
```

- 必要なもの：.NET SDK（6 以降）。.NET Framework 4.8 の参照アセンブリと Newtonsoft.Json は NuGet から自動で入る。NI-DAQmx は不要。
- 最後に `N / N 件成功` と出て、終了コード 0 なら成功。DmaCpcWatcherGui.sln には入れていない。
- 本体のソースのうち画面以外（MeasurementController.cs など）をそのままコンパイルする。NI-DAQmx は `Stubs/NiDaqmxStub.cs` の代用品。

## 何を確かめているか（HvShutdownTests.cs）

- 設定が OFF（既定）なら、変更前の finally と同じ命令列：AO 0 V → CPC 停止 → 出力無効（DO High）。
- 設定ファイルにキーがなければ OFF。
- ON なら 5000 V から 500 V/s・200 ms ごとに 100 V ずつ下げ、最後に 0 V・CPC 停止・出力無効。約 9.8 s。
- 上限時間（HvRampDownMaxSec）を超えるときは速さを上げて収める。
- 下げる途中で例外が出たら、すぐ 0 V にして出力無効。
- 中止のときも下げる（ShutDown は中止の合図を見ない。MeasurementController の finally から呼ぶ）。

## 追加した設定（App.config の appSettings、提案・既定 OFF）

| キー | 既定 | 意味 |
|---|---|---|
| HvRampDownEnabled | false | true で走査の終わりに HV を少しずつ下げる。false なら今と同じく一気に 0 V |
| HvRampDownRateVPerSec | 500 | 下げる速さ [V/s]（HV の電圧） |
| HvRampDownStepMs | 200 | 1 段の時間 [ms] |
| HvRampDownMaxSec | 20 | 下げる時間の上限 [s]。ESIcontrol の待ちの余裕（DmaSafetyMarginMs = 30 s）より短くする |

下げている間の CPC データは平均・raw に入れない。送った電圧と時刻は results の `*_hvramp.csv` とログに残す。
