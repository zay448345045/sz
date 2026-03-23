namespace DB
{
	public static class WindowMessageIDEnum
	{
		private static readonly WindowMessageTableRecord[] records = new WindowMessageTableRecord[186]
		{
			new WindowMessageTableRecord(0, "EntryConfirmGuest", 0, 1, 3, "INFORMATION", "", "Aimeを使わずゲストプレイで開始します！\nよろしいですか？\n\n※ゲームのクリア状況などは記録されません", "", -1, ""),
			new WindowMessageTableRecord(1, "EntryDisplayPleaseWait", 0, 1, 4, "しばらくお待ちください", "", "隣のプレイヤーが操作中です", "", -1, ""),
			new WindowMessageTableRecord(2, "EntryConfirmNewAime", 0, 1, 0, "ユーザーデータ作成を行いますか？", "", "Aimeでプレイするには、このカード・携帯電話に\nユーザーデータ作成を行う必要があります。(無料)\n\n<color=#FF0000>※すでにAimeでご利用中のカード・携帯電話からの\n\u3000データ移行先としては、使用できなくなります</color>\n\n【新規Aimeとして使用する場合】\nはいボタンを押してユーザーデータを作成してください。\n\n【データ移行先として使用する場合】\nいいえボタンを押した後、\n左上のアクセスコードボタンを押してください。", "", -1, ""),
			new WindowMessageTableRecord(3, "EntryConfirmNewUser", 0, 1, 3, "新規Aimeでプレイしますか？", "", "チュートリアル ＋ １曲プレイが無料！！\nさらに<color=#FF4000>２人プレイ</color>なら<color=#FF4000>無料で４曲</color>プレイできます！", "", -1, ""),
			new WindowMessageTableRecord(4, "EntryConfirmExistingAime", 0, 0, 4, "INFORMATION", "", "このAimeでプレイを開始しますか？", "", -1, ""),
			new WindowMessageTableRecord(5, "EntryConfirmInheritAime", 0, 0, 3, "このAimeでプレイを開始しますか？", "", "現在のデータをmaimai でらっくす に引き継ぎます\n\n※引き継ぎ後にmaimai FiNALEをプレイしても、\nｍaimai でらっくす に更新データは反映されません", "", -1, ""),
			new WindowMessageTableRecord(6, "EntryConfirmNewAimeSp", 0, 1, 3, "このAimeでプレイを開始しますか？", "", "この新規Aimeは、前回正常にログアウトされていません\nクレジットを使用して新規プレイを行いますか？", "", -1, ""),
			new WindowMessageTableRecord(7, "EntryConfirmExistingAimeEvent", 0, 0, 4, "このAimeでプレイを開始しますか？", "", "現在、大会(イベント)モード中のため、\nプレイ結果は保存されません", "", -1, ""),
			new WindowMessageTableRecord(8, "EntryConfirmExistingAimeOldUser", 1, 0, 4, "このAimeでプレイを開始しますか？", "", "バージョンが異なるため、現在のデータを\n新バージョンに引き継ぎます\n※引き継ぎを行うと、以前のバージョンで\nプレイできなくなります", "", -1, ""),
			new WindowMessageTableRecord(9, "EntryWaitPartner", 0, 1, 4, "他のプレイヤーを待っています", "", "タイムスキップボタンを長押しで受付終了します", "", -1, ""),
			new WindowMessageTableRecord(10, "EntryNoticeFelicaRegistration", 0, 1, 4, "INFORMATION", "", "この携帯電話はAimeとして利用できます\n(ユーザーデータは作成されておりません)", "", -1, ""),
			new WindowMessageTableRecord(11, "EntryConfirmFelicaSite", 0, 1, 3, "Aimeサービスサイトに登録しますか？", "", "Aimeサービスサイトに登録すると\n機種変更や紛失・故障などのトラブルが\n起きたときにデータを引き継ぐことができます", "", -1, ""),
			new WindowMessageTableRecord(12, "EntryConfirmAccessCode", 0, 1, 4, "アクセスコードを表示します", "", "Aime対応カードまたは対応携帯電話を\nAimeリーダーにタッチしてください", "", -1, ""),
			new WindowMessageTableRecord(13, "EntryErrorAimeUnknown", 0, 1, 4, "読み込みに失敗しました", "", "Aimeとして利用可能なカード・携帯電話か確認の上、\n再度読み込みを試してください", "", -1, ""),
			new WindowMessageTableRecord(14, "EntryErrorAimeLogin", 0, 1, 4, "ログアウトされていないAimeです", "", "現在使用中のAimeか、\nログアウトが正常におこなわれていません\n約15分後に、再度読み込みを試してください", "", -1, ""),
			new WindowMessageTableRecord(15, "EntryErrorAimeEventNew", 0, 1, 4, "ユーザーデータ作成が必要です", "", "現在、大会(イベント)モード中のため、\n新規ユーザーデータ作成はできません", "", -1, ""),
			new WindowMessageTableRecord(16, "EntryErrorAimeEventInherit", 0, 1, 4, "引き継ぎが必要なAimeです", "", "現在、大会(イベント)モード中のため、\nデータの引き継ぎはできません", "", -1, ""),
			new WindowMessageTableRecord(17, "EntryErrorAimeVersion", 0, 1, 4, "バージョンが異なるAimeです", "", "現在のバージョンでは、\nこのAimeを使用してプレイできません", "", -1, ""),
			new WindowMessageTableRecord(18, "EntryErrorAimeVersionInherit", 0, 1, 4, "このAimeは引き継ぎができません", "", "引き継ぎができるのは、maimai FiNALEを\nプレイしているAimeのみとなります", "", -1, ""),
			new WindowMessageTableRecord(19, "EntryErrorAimeNetwork", 0, 1, 4, "ネットワークに接続できませんでした", "", "再度読み込みを試してください", "", -1, ""),
			new WindowMessageTableRecord(20, "EntryErrorAimeFatal", 0, 1, 4, "現在Aimeでのプレイができません", "", "Aimeリーダーの接続か機器に問題があり、\nAimeの読み込みができません", "", -1, ""),
			new WindowMessageTableRecord(21, "EntryErrorAimeOverlap", 0, 1, 4, "現在使用中のAimeです", "", "同じAimeでエントリーすることはできません", "", -1, ""),
			new WindowMessageTableRecord(22, "EntryErrorOldServerDown", 0, 1, 4, "サーバーメンテナンス中", "", "現在、Aimeの新規作成と引き継ぎはできません", "", -1, ""),
			new WindowMessageTableRecord(23, "EntryDoneEntryTwoPlayer", 0, 1, 4, "２人プレイボーナス！", "", "遊べる曲数が３→４曲にUPしました！", "", -1, ""),
			new WindowMessageTableRecord(24, "EntryDoneEntryTwoPlayerNew", 0, 1, 4, "２人プレイボーナス！", "", "無料で遊べる曲数が１→４曲にUPしました！", "", -1, ""),
			new WindowMessageTableRecord(25, "EntryDoneEntryDailyBonus", 0, 1, 4, "デイリー曲数UPボーナス！", "", "遊べる楽曲が３→４曲にUPしました！", "", -1, ""),
			new WindowMessageTableRecord(26, "EntryDoneEntryWeekdayBonus", 0, 1, 4, "平日早得曲数UPボーナス！", "", "遊べる楽曲が３→４曲にUPしました！", "", -1, ""),
			new WindowMessageTableRecord(27, "EntryErrorAccessCodeRead", 0, 1, 4, "読み込みに失敗しました", "", "Aimeとして利用可能なカード・携帯電話か確認の上、\n再度読み込みを試してください", "", -1, ""),
			new WindowMessageTableRecord(28, "EntryErrorAccessCodeRegistration", 0, 1, 4, "ユーザーデータ作成が必要です", "", "ユーザーデータ作成がされていないため、\nアクセスコードを表示できません\n\n※データ移行先として使用する場合は、\nカード裏に記載されているアクセスコードを確認し、\nAimeサービスサイトでデータ移行を行ってください。", "", -1, ""),
			new WindowMessageTableRecord(29, "PhotoNotRegistNet", 0, 1, 3, "アップロードについて", "", "「maimaiでらっくすNET」の登録が必要です\n\nアップロード以外にもプレイ結果の確認や\nオプション設定などができます！\n\n詳しくは公式サイトを確認してみてくださいね", "", -1, ""),
			new WindowMessageTableRecord(30, "PhotoUploadConfirm", 0, 0, 4, "アップロードを行いますか？", "", "１回のプレイでアップロードできるのは、\n１枚のみです", "", -1, ""),
			new WindowMessageTableRecord(31, "PhotoUploadContract", 0, 1, 0, "利用規約", "", "<align=\"left\"><size=80%>・撮影した写真画像は、インターネットを通じて\n\u3000maimai でらっくす NETにアップロードし、\n\u3000お客様の端末にダウンロードすることができます。\n\u3000お客様は自らの肖像及び映りこんでいる周囲の状況が\n\u3000インターネット上に掲載されることをご認識頂くと共に、\n\u3000写真画像の内容、アップロードやダウンロードの可否をご検討、\n\u3000ご判断頂いた上でアップロードやダウンロードを行ってください。\n・お客様が写真画像をアップロードされたこと及びダウンロードされた\n\u3000写真画像を利用し又は公開することにより、\n\u3000お客様自身または第三者との間におけるトラブルが発生し、\n\u3000損害が発生した場合においても、\n\u3000弊社は責任を負わないものとします。\n・弊社は、理由の如何を問わず、 いつでも表示された写真画像を\n\u3000削除することができ､ また、 お客様又は第三者に対して削除を\n\u3000求めることができるものとし、 お客様は弊社から写真画像の\n\u3000削除を求められたときは直ちに写真画像を削除するものとします。\n", "※1回のプレイでアップロードできるのは、1枚のみです。\n\n</size><align=\"center\">上記に同意しますか?", -1, ""),
			new WindowMessageTableRecord(32, "PhotoUploadDone", 0, 1, 3, "アップロードを受付ました", "", "プレイ終了後、約1時間以内に\nmaimaiNETへアップロードされます\n\nアップされた画像はmaimaiでらっくすNETで、\n確認してみてくださいね", "", -1, ""),
			new WindowMessageTableRecord(33, "NameEntryDescription", 0, 1, 4, "名前を入力してください", "", "「END」を選択で入力完了になります", "", -1, ""),
			new WindowMessageTableRecord(34, "NameEntryConfirm", 0, 1, 4, "この名前でよろしいですか？", "", "※入力した名前はゲーム中や\nmaimaiでらっくすNETなどで公開されます", "", -1, ""),
			new WindowMessageTableRecord(35, "NameEntryNgwordInfo", 1, 2, 4, "名前を「maimai」に変更しました", "", "使用禁止用語が入力されていました", "", -1, ""),
			new WindowMessageTableRecord(36, "NameEntryNotEnteredInfo", 1, 2, 4, "名前を「maimai」に変更しました", "", "文字の入力が無い、もしくはスペースのみ\n入力されていました", "", -1, ""),
			new WindowMessageTableRecord(37, "NameEntryWelcomeInfo", 0, 0, 4, "ようこそ「maimaiでらっくす」へ！", "", "この名前で登録を行います\n<size=70%>※名前はmaimaiでらっくすNETで変更可能です</size>", "", -1, ""),
			new WindowMessageTableRecord(38, "NameEntryTimeupInfo01", 1, 2, 3, "タイムアップ", "", "名前は入力されている内容になります", "", -1, ""),
			new WindowMessageTableRecord(39, "NameEntryTimeUpInfo02", 1, 2, 3, "タイムアップ", "", "使用禁止用語が入力されていたため、\n名前を「maimai」に変更しました", "", -1, ""),
			new WindowMessageTableRecord(40, "NameEntryTimeUpInfo03", 1, 2, 3, "タイムアップ", "", "文字の入力が無い、\nもしくはスペースのみの入力だったため、\n名前を「maimai」に変更しました", "", -1, ""),
			new WindowMessageTableRecord(41, "PlayPreparationWait", 0, 2, 4, "", "", "しばらくお待ちください", "", -1, ""),
			new WindowMessageTableRecord(42, "PlayPreparationCancel", 0, 2, 4, "楽曲セレクトに戻りました", "", "プレイしたい楽曲を相談してみてね", "", 3000, ""),
			new WindowMessageTableRecord(43, "FreedomModeTimeUp", 0, 1, 4, "タイムアップ！", "", "制限時間がゼロになりました\n楽曲プレイを終了します", "", -1, ""),
			new WindowMessageTableRecord(44, "CollectionAttentionMaxFavorite", 1, 1, 4, "お気に入り登録枠がいっぱいです！", "", "お気に入り登録できるのは最大２０件までです\n登録済のコレクションはお気に入りリストで確認できます", "", 5000, ""),
			new WindowMessageTableRecord(45, "CollectionAttentionEmptyFavorite", 0, 1, 4, "", "", "お気に入り登録したコレクションはありません", "", 3000, ""),
			new WindowMessageTableRecord(46, "CollectionCategorySelectAnnounce", 0, 1, 3, "", "", "設定したいカテゴリを選んでね", "", -1, ""),
			new WindowMessageTableRecord(47, "CollectionSelectAnnounce", 0, 1, 3, "", "", "セットしたいアイコンを選択してね！", "", -1, ""),
			new WindowMessageTableRecord(48, "CollectionGotoFavorite", 0, 1, 3, "", "", "1P<sprite name=left_arrow>ボタンでおきにいりに移動するよ\u3000おきにいりは最大で20件登録できます", "", -1, ""),
			new WindowMessageTableRecord(49, "CollectionGotoCollectionCustom", 0, 1, 3, "", "", "1P<sprite name=left_arrow>ボタンでコレクションカスタムに戻るよ", "", -1, ""),
			new WindowMessageTableRecord(50, "CollectionGetAnnounceInfo", 0, 1, 4, "", "", "くわしくはコレクションカスタムでチェック！", "", -1, ""),
			new WindowMessageTableRecord(51, "GhostDifficultyInfomation", 0, 0, 3, "オトモダチ対戦", "", "対戦結果が「うでまえ」に影響するよ！\n勝利すると「ちほー」の移動距離がUPするよ！", "", -1, ""),
			new WindowMessageTableRecord(52, "NetworkErrorToGuest", 1, 1, 4, "ネットワークエラー", "", "ネットワークエラーが発生しました\nゲストでプレイを開始します", "", 5000, ""),
			new WindowMessageTableRecord(53, "TutorialSelectInfo", 0, 1, 4, "", "", "あそびかた説明をプレイしますか？", "", -1, ""),
			new WindowMessageTableRecord(54, "TutorialEnter", 0, 1, 4, "", "", "あそびかた説明を開始します♪", "", -1, ""),
			new WindowMessageTableRecord(55, "TutorialExit", 0, 1, 4, "", "", "あそびかた説明をスキップします", "", -1, ""),
			new WindowMessageTableRecord(56, "NextTrackTips01", 0, 1, 3, "まずはクリアを目指そう！", "", "達成率が80%以上でクリアだよ", "", -1, ""),
			new WindowMessageTableRecord(57, "NextTrackTips02", 0, 1, 3, "狙え！フルコンボ！", "", "ミスを１回も出さなかったらフルコンボ！", "", -1, ""),
			new WindowMessageTableRecord(58, "NextTrackTips03", 0, 1, 3, "ボタン派？タッチ派？", "", "タップやホールドは、ボタンでも画面タッチでもOK！", "", -1, ""),
			new WindowMessageTableRecord(59, "NextTrackTips04", 0, 1, 3, "赤いアイツを見逃すな！", "", "ブレイク(赤いノーツ)は高得点！", "", -1, ""),
			new WindowMessageTableRecord(60, "NextTrackTips05", 0, 1, 3, "スライド、実はすぐに動かない", "", "☆を叩いて１拍後に動き始めるよ！", "", -1, ""),
			new WindowMessageTableRecord(61, "NextTrackTips06", 0, 1, 3, "たくさんのタッチノーツ", "", "タッチノーツが同時にいっぱい出てきたら\n手を広げてまとめてドーン！と！", "", -1, ""),
			new WindowMessageTableRecord(62, "NextTrackTips07", 0, 1, 3, "ヘッドホンジャックは画面の下！", "", "トラックスタート前に音量が調整できるよ", "", -1, ""),
			new WindowMessageTableRecord(63, "NextTrackTips08", 0, 1, 3, "手袋のススメ", "", "遊びやすさがアップするよ！\n本当に遊びやすさがアップするよ！！", "", -1, ""),
			new WindowMessageTableRecord(64, "NextTrackTips09", 0, 1, 3, "２台あるお店なら…", "", "同時に４人で遊べる！\nトラックスタート前に募集を選んでね", "", -1, ""),
			new WindowMessageTableRecord(65, "NextTrackTips10", 0, 1, 3, "楽曲を探しやすくするには…", "", "<color=#51bcf3><sprite name=left_arrow_w></color> <color=#ff4100><sprite name=right_arrow_w></color>ボタンで楽曲ならべかえ！\nあいうえお順とかあるよ", "", -1, ""),
			new WindowMessageTableRecord(66, "NextTrackTips11", 0, 1, 3, "楽曲を探しやすくするには…", "", "<color=#51bcf3><sprite name=left_arrow_w></color> <color=#ff4100><sprite name=right_arrow_w></color>ボタンで楽曲ならべかえ！\nあいうえお順とかあるよ", "", -1, ""),
			new WindowMessageTableRecord(67, "NextTrackTips12", 0, 1, 3, "２番と７番を同時押し！", "", "「でらっくす」と「スタンダード」の譜面が切り替わるよ", "", -1, ""),
			new WindowMessageTableRecord(68, "NextTrackTips13", 0, 1, 3, "キャラクターを育てよう", "", "レベル９で覚醒！移動距離アップ！\nアイコンももらえるよ！", "", -1, ""),
			new WindowMessageTableRecord(69, "NextTrackTips14", 0, 1, 3, "推しメンを固定したい！", "", "推しメンはロックしておけば\nおまかせで選択しても変わらずそのまま！", "", -1, ""),
			new WindowMessageTableRecord(70, "NextTrackTips15", 0, 1, 3, "アイコン撮影してみた？", "", "エントリーの後に撮影できるよ", "", -1, ""),
			new WindowMessageTableRecord(71, "NextTrackTips16", 0, 1, 3, "リザルトをアップロード！", "", "撮影した写真と一緒にSNSへ投稿できるよ", "", -1, ""),
			new WindowMessageTableRecord(72, "NextTrackTips17", 0, 1, 3, "maimaiでらっくすNET", "", "無料！機能豊富！検索！", "", -1, ""),
			new WindowMessageTableRecord(73, "NextTrackTips18", 0, 1, 3, "MASTERを遊ぶには？", "", "EXPERT以上をランクS(97%)クリア！\nゴールドパスなら、すぐ遊べる！", "", -1, ""),
			new WindowMessageTableRecord(74, "NextTrackTips19", 0, 1, 3, "MASTERを遊ぶには？", "", "EXPERT以上をランクS(97%)クリア！\nゴールドパスなら、すぐ遊べる！", "", -1, ""),
			new WindowMessageTableRecord(75, "NextTrackTips20", 0, 1, 3, "ゴールドパスなら…", "", "移動距離アップ！MASTER解放！\nカードメイカーでゲットだ", "", -1, ""),
			new WindowMessageTableRecord(76, "NextTrackTips21", 0, 1, 3, "ゴールドパスなら…", "", "移動距離アップ！MASTER解放！\nカードメイカーでゲットだ", "", -1, ""),
			new WindowMessageTableRecord(77, "NextTrackTips22", 0, 1, 3, "合体する、でらっくすパス", "", "２人で遊ぶとき、同じでらっくすパスを使うと\n効果が更にパワーアップ！", "", -1, ""),
			new WindowMessageTableRecord(78, "NextTrackTips23", 0, 1, 3, "でらっくすパスを１回読み込ませれば…", "", "次からパスが無くても選択できるよ", "", -1, ""),
			new WindowMessageTableRecord(79, "NextTrackTips24", 0, 1, 3, "でらっくすレーティングって何？", "", "腕前をあらわす数値だよ\n５０００到達で一人前！", "", -1, ""),
			new WindowMessageTableRecord(80, "NextTrackTips25", 0, 1, 3, "でらっくすレーティングって何？", "", "腕前をあらわす数値だよ\n５０００到達で一人前！", "", -1, ""),
			new WindowMessageTableRecord(81, "NextTrackTips26", 0, 1, 3, "レーティングが上がらない件 1/3", "", "新曲枠があるよ", "", -1, ""),
			new WindowMessageTableRecord(82, "NextTrackTips27", 0, 1, 3, "レーティングが上がらない件 1/3", "", "新曲枠があるよ", "", -1, ""),
			new WindowMessageTableRecord(83, "NextTrackTips28", 0, 1, 3, "レーティングが上がらない件 1/3", "", "新曲枠があるよ", "", -1, ""),
			new WindowMessageTableRecord(84, "NextTrackTips29", 0, 1, 3, "レーティングが上がらない件 2/3", "", "旧バージョン楽曲枠があるよ", "", -1, ""),
			new WindowMessageTableRecord(85, "NextTrackTips30", 0, 1, 3, "レーティングが上がらない件 2/3", "", "旧バージョン楽曲枠があるよ", "", -1, ""),
			new WindowMessageTableRecord(86, "NextTrackTips31", 0, 1, 3, "レーティングが上がらない件 2/3", "", "旧バージョン楽曲枠があるよ", "", -1, ""),
			new WindowMessageTableRecord(87, "NextTrackTips32", 0, 1, 3, "レーティングが上がらない件 3/3", "", "オトモダチ対戦で勝つ！\n昇格でレーティングアップ！", "", -1, ""),
			new WindowMessageTableRecord(88, "NextTrackTips33", 0, 1, 3, "レーティングが上がらない件 3/3", "", "オトモダチ対戦で勝つ！\n昇格でレーティングアップ！", "", -1, ""),
			new WindowMessageTableRecord(89, "NextTrackTips34", 0, 1, 3, "レーティングが上がらない件 3/3", "", "オトモダチ対戦で勝つ！\n昇格でレーティングアップ！", "", -1, ""),
			new WindowMessageTableRecord(90, "NextTrackTips35", 0, 1, 3, "時間貸し！フリーダムモード", "", "エントリー時右上のボタンに注目！\n１人プレイ専用モードだよ", "", -1, ""),
			new WindowMessageTableRecord(91, "NextTrackTips36", 0, 1, 3, "でらっくスコア", "", "更なる精度が求められるスコアだよ\n限界に挑戦！", "", -1, ""),
			new WindowMessageTableRecord(92, "IconPhotoContract", 0, 1, 0, "利用規約", "", "<align=\"left\">・撮影した写真画像はアイコンとしてmaimaiでらっくす\n\u3000に関する以下の場所で表示されます。\n\u3000お客様はご確認の上、同意してご利用ください。\n\n\u3000\u3000\u3000１）ゲームプレイ中のプロフィール\n\u3000\u3000\u3000２）maimaiでらっくすNETのプロフィール\n\u3000\u3000\u3000\u3000（他プレイヤーはフレンドまで閲覧可能）\n\n・写真画像の表示により、お客様自身または第三者との\n\u3000間におけるトラブルが発生し、損害が発生した場合に\n\u3000おいても、弊社は責任を負わないものとします。\n\n・弊社は、理由の如何に問わず、いつでも表示された\n\u3000写真画像を削除することができるものとします。\n\n<align=\"center\">※再度撮影した場合、上書き保存されます。\n\n<size=120%>上記に同意しますか？</size>\n", "", -1, ""),
			new WindowMessageTableRecord(93, "ClassicModeSelectMessage", 0, 1, 3, "クラシックモードではじめます", "", "となりのプレイヤーがクラシックモードを選択しました", "", -1, ""),
			new WindowMessageTableRecord(94, "CharacterSelectAutoMessage", 0, 1, 3, "", "", "移動力が高い、つあーメンバーを選びます", "", -1, ""),
			new WindowMessageTableRecord(95, "CardReadFailedMessage", 0, 1, 4, "INFORMATION", "", "カード読み込みに失敗しました\nもしくは使用できないカードです", "", -1, ""),
			new WindowMessageTableRecord(96, "CodeReadInsertCardMessage", 1, 1, 3, "INFORMATION", "", "カードが挿したままになっています\n忘れずにお持ち帰りください", "", 5000, ""),
			new WindowMessageTableRecord(97, "FreedomModeTerminationMessage", 0, 1, 4, "INFORMATION", "", "強制終了の操作を受け付けました\n制限時間をゼロにしますか？", "", -1, ""),
			new WindowMessageTableRecord(98, "DataSaveStart", 0, 0, 4, "サーバーと通信中です", "", "しばらくお待ちください", "", -1, ""),
			new WindowMessageTableRecord(99, "DataSaveError", 1, 0, 4, "", "", "データ保存に失敗しました\n今回のプレイ結果は反映されません", "", -1, ""),
			new WindowMessageTableRecord(100, "TakeOverInfo01", 0, 1, 3, "プレイヤーデータの引き継ぎ①", "", "「maimai FiNALE」までの楽曲で本作でも\nプレイできる譜面は、以下のものが引き継がれます\n\n<align=\"left\">\u3000\u3000・達成率(100%以上は新システムに合わせて変換)\n\u3000\u3000・FULL COMBO/ALL PERFECTアイコン\n\u3000\u3000・SYNCアイコン(新システムに合わせて変換)\n\n\u3000\u3000※「maimai FiNALE」までのMASTER、\n\u3000\u3000\u3000Re:MASTER譜面は、全て解禁状態になります", "", -1, ""),
			new WindowMessageTableRecord(101, "TakeOverInfo02", 0, 1, 3, "プレイヤーデータの引き継ぎ②", "", "コレクションは、一部を除く下記のものが\n早朝の定期メンテナンス後に引き継がれます\n<align=\"left\">\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000・アイコン\n\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000・ネームプレート\n\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000・称号</align=\"left\">\n\n※引き継ぎが行われるのは、一度限りです", "", -1, ""),
			new WindowMessageTableRecord(102, "Warning", 1, 1, 4, "WARNING", "", "ネットワークに接続されていません\n一部の楽曲がプレイできません\nAimeを利用できません", "", -1, ""),
			new WindowMessageTableRecord(103, "CodeReadFirst", 0, 1, 3, "でらっくすパスを使ってみよう！", "", "難易度MASTER解放など色々効果があるよ", "", -1, ""),
			new WindowMessageTableRecord(104, "CodeReadOutOfService", 0, 1, 3, "ブースト期間切れのでらっくすパス", "", "おまけ効果として、\nレーティング対象楽曲が見れるようになるよ\n\n別のAimeで使用しても同じ効果になるので、\n使ったことがない友達にプレゼントするのもオススメ！", "", -1, ""),
			new WindowMessageTableRecord(105, "CodeReadNotHave", 0, 1, 4, "別のAimeで印刷したでらっくすパス", "", "おまけ効果として、\nレーティング対象楽曲が見れるようになるよ\n", "", -1, ""),
			new WindowMessageTableRecord(106, "SimpleSettingFirst", 0, 1, 2, "アイコン撮影をしてみよう！", "", "", "", -1, "UI_CWD_FirstInfo_008"),
			new WindowMessageTableRecord(107, "SinmpeSettingNewFrame", 0, 1, 4, "期間限定 撮影フレーム追加！", "", "新しい撮影フレームで記念にアイコンを作ってみてね！", "", -1, ""),
			new WindowMessageTableRecord(108, "MapSelectFirst", 0, 1, 2, "ちほーを選ぼう！", "", "", "", -1, "UI_CWD_FirstInfo_010"),
			new WindowMessageTableRecord(109, "CharaSelectFirst", 0, 1, 2, "つあーメンバーをセットしよう！", "", "", "", -1, "UI_CWD_FirstInfo_011"),
			new WindowMessageTableRecord(110, "CharaSelectGoodBad", 0, 1, 2, "ちほーに合わせたつあメン選び", "", "", "", -1, "UI_CWD_FirstInfo_012"),
			new WindowMessageTableRecord(111, "CategorySelectFirst", 0, 1, 2, "カテゴリを選ぼう", "", "", "", -1, "UI_CWD_FirstInfo_014"),
			new WindowMessageTableRecord(112, "MusicSelectFirst", 0, 1, 2, "楽曲を選ぼう", "", "", "", -1, "UI_CWD_FirstInfo_015"),
			new WindowMessageTableRecord(113, "PlayReadyFirst", 0, 1, 2, "楽曲プレイの準備をしよう！", "", "", "", -1, "UI_CWD_FirstInfo_016"),
			new WindowMessageTableRecord(114, "DxStandardFirst", 0, 1, 2, "でらっくす/スタンダード譜面のきりかえ", "", "", "", -1, "UI_CWD_FirstInfo_017"),
			new WindowMessageTableRecord(115, "OtomodachiFirst", 0, 1, 2, "オトモダチ対戦をやってみよう", "", "", "", -1, "UI_CWD_FirstInfo_038"),
			new WindowMessageTableRecord(116, "RateCategoryFirst", 0, 1, 3, "RATING対象楽曲を確認してみよう", "", "キミのでらっくすRATINGに影響がある楽曲が並ぶよ\n記録更新できそうな楽曲を探してみてね", "", -1, ""),
			new WindowMessageTableRecord(117, "CharaAwakeFirst", 0, 1, 3, "覚醒させてコレクションを集めよう！", "", "つあーメンバーごとに覚醒１回でアイコンGET！\nちほーごとのトータル回数でも、ご褒美があるよ", "", -1, ""),
			new WindowMessageTableRecord(118, "TotalResultFirst", 0, 1, 2, "プレイ結果を確認してみよう", "", "", "", -1, "UI_CWD_FirstInfo_021"),
			new WindowMessageTableRecord(119, "CollectionCustomFirst", 0, 1, 3, "コレクションをセットしてみよう！", "", "セットしたコレクションは上画面に表示されるよ\n新しいコレクションをGETしたら確認してみてね", "", -1, ""),
			new WindowMessageTableRecord(120, "DxPassFirst", 0, 1, 2, "でらっくすパスを印刷してみよう！", "", "", "", -1, "UI_CWD_FirstInfo_023"),
			new WindowMessageTableRecord(121, "FreedomFirst", 0, 1, 0, "フリーダムモードのルール", "", "<align=\"left\">・となりの画面に制限時間を表示しています\r\n・カテゴリセレクト～楽曲リザルトの間でカウントします\r\n・楽曲プレイ中、3・4・5・6番ボタンを長押し\r\n\u3000することで楽曲プレイ開始時に戻ります\r\n\u3000（宴会場カテゴリでは適用されません）\r\n・Aimeをかざし、となりの画面で操作することで\r\n\u3000制限時間をゼロにして強制終了することができます\r\n・制限時間が2分以下になると、\r\n\u3000ロング楽曲の選択/クイックリトライができなくなります", "", -1, ""),
			new WindowMessageTableRecord(122, "SortFirst", 0, 1, 3, "ソート設定の有効箇所", "", "ここで設定できるカテゴリにのみ\nソート設定が反映されます", "", -1, ""),
			new WindowMessageTableRecord(123, "AimeUseNotice", 0, 1, 2, "Aimeを使ってみよう！", "", "", "", -1, "UI_CWD_FirstInfo_026"),
			new WindowMessageTableRecord(124, "MusicSelectCanceRecruit", 0, 1, 4, "募集がキャンセルされました", "", "プレイする楽曲を選び直してください", "", 2000, ""),
			new WindowMessageTableRecord(125, "MusicSelectCancelConfirmHost", 0, 1, 4, "楽曲セレクトに戻ります", "", "店内マッチング募集がキャンセル\nされますが、よろしいですか？", "", -1, ""),
			new WindowMessageTableRecord(126, "MusicSelectCancelConfirmClient", 0, 1, 4, "楽曲セレクトに戻ります", "", "店内マッチングの参加がキャンセル\nされますが、よろしいですか？", "", -1, ""),
			new WindowMessageTableRecord(127, "MusicSelectConfirmTrackStart", 0, 2, 4, "準備中のプレイヤーがいます", "", "トラックスタートしてもよろしいですか？", "", -1, ""),
			new WindowMessageTableRecord(128, "MusicSelectForceTrackStart", 0, 2, 4, "トラックスタートします", "", "募集したプレイヤーがトラックスタートしました", "", 2000, ""),
			new WindowMessageTableRecord(129, "MusicSelectWaitToHost", 0, 2, 4, "募集したプレイヤーを待っています", "", "募集したプレイヤーの操作が完了するまで\nしばらくお待ちください", "", -1, ""),
			new WindowMessageTableRecord(130, "PhotoAgree", 0, 1, 3, "記念撮影について", "", "楽曲プレイ終了時に撮影した写真を\nあとで確認やアップロードができます\n\n記念撮影を行いますか？", "", -1, ""),
			new WindowMessageTableRecord(131, "NetworkErrorUpPlaylog", 1, 1, 4, "ネットワークエラー", "", "ネットワークエラーが発生しました\n以降のデータの保存が行われません", "", 5000, ""),
			new WindowMessageTableRecord(132, "NetworkError", 1, 1, 4, "ネットワークエラー", "", "サーバーとの通信に失敗しました", "", -1, ""),
			new WindowMessageTableRecord(133, "EntryError", 1, 1, 4, "", "", "クレジットが不足しているため\nエントリーできませんでした", "", -1, ""),
			new WindowMessageTableRecord(134, "MapCounterStop", 0, 1, 4, "", "", "クリアおめでとうございます！\n次回のマップ追加までおまちください", "", -1, ""),
			new WindowMessageTableRecord(135, "BossAppearFirst", 0, 1, 2, "ボスオトモダチ登場！", "", "", "", -1, "UI_CWD_FirstInfo_034"),
			new WindowMessageTableRecord(136, "BossStayHint", 0, 1, 2, "クラスを上げるには？", "", "", "", -1, "UI_CWD_FirstInfo_033"),
			new WindowMessageTableRecord(137, "TrackSkip3Second", 1, 1, 3, "ATTENTION!", "", "トラックスキップ入力中!!\n３秒後、プレイを終了します", "", -1, ""),
			new WindowMessageTableRecord(138, "TrackSkip2Second", 1, 1, 3, "ATTENTION!", "", "トラックスキップ入力中!!\n２秒後、プレイを終了します", "", -1, ""),
			new WindowMessageTableRecord(139, "TrackSkip1Second", 1, 1, 3, "ATTENTION!", "", "トラックスキップ入力中!!\n１秒後、プレイを終了します", "", -1, ""),
			new WindowMessageTableRecord(140, "CharaLockInfo", 0, 1, 2, "INFORMATION", "", "", "", -1, "UI_CWD_FirstInfo_030"),
			new WindowMessageTableRecord(141, "LoginBonusFirst01", 0, 1, 2, "新しく「パートナー」が追加！", "", "", "", -1, "UI_CWD_FirstInfo_027"),
			new WindowMessageTableRecord(142, "LoginBonusFirst02", 0, 1, 2, "パートナーがナビゲーションするよ！", "", "", "", -1, "UI_CWD_FirstInfo_029"),
			new WindowMessageTableRecord(143, "LoginBonusFirst03", 0, 1, 2, "すたんぷカードを選びスタンプを集めよう", "", "", "", -1, "UI_CWD_FirstInfo_028"),
			new WindowMessageTableRecord(144, "CollectionPartnerFIrst", 0, 1, 4, "INFORMATION", "", "新しい「パートナー」が選べるよ！", "", -1, ""),
			new WindowMessageTableRecord(145, "TransferDx01", 0, 1, 0, "以下のデータが引き継がれます", "", "・プレイヤーデータ\n・スコアデータ\n・楽曲／譜面の解禁状況\n・ちほー進行\n・コレクション\n・チケット\n・オプション設定（一部）", "", -1, ""),
			new WindowMessageTableRecord(146, "TransferDx02", 0, 1, 0, "レーティング／クラス／段位について", "", "各曲のレーティング値は引き継がれますが、\nレベルや対象楽曲の更新によりレーティング値は\n大きく変動する場合があります。\nクラス・段位は前バージョンでの結果に\n応じて再設定が行われます。", "", -1, ""),
			new WindowMessageTableRecord(147, "TransferDx03", 1, 1, 0, "ATTENTION!", "", "データ通信が失敗しました\n“GUEST”になります", "", -1, ""),
			new WindowMessageTableRecord(148, "PassportCamera", 0, 1, 2, "INFORMATION", "", "", "", -1, "UI_CWD_FirstInfo_031"),
			new WindowMessageTableRecord(149, "CharaSelectCut", 0, 1, 2, "つあーメンバー編成の切り替えをしよう！", "", "", "", -1, "UI_CWD_FirstInfo_032"),
			new WindowMessageTableRecord(150, "SpecialBossAppear", 0, 1, 2, "勝利して伝導楽曲をゲット！", "", "", "", -1, "UI_CWD_FirstInfo_035"),
			new WindowMessageTableRecord(151, "PhotoShootCancel", 0, 1, 4, "", "", "アイコン撮影をキャンセルします。よろしいですか？", "", -1, ""),
			new WindowMessageTableRecord(152, "FBRFirst", 0, 1, 2, "オトモダチに勝利して、クラスポイントを貯めよう！", "", "", "", -1, "UI_CWD_FirstInfo_038"),
			new WindowMessageTableRecord(153, "FBRClassPoint", 0, 1, 2, "クラスポイントについて", "", "", "", -1, "UI_CWD_FirstInfo_039"),
			new WindowMessageTableRecord(154, "FBRLegend", 0, 1, 2, "クラス「LEGEND」到達！", "", "", "", -1, "UI_CWD_FirstInfo_040"),
			new WindowMessageTableRecord(155, "TicketSelectFirst", 0, 1, 2, "チケット登場！", "", "", "", -1, "UI_CWD_FirstInfo_036"),
			new WindowMessageTableRecord(156, "ModeSelectSinRankAdd", 0, 1, 2, "挑戦してみよう！", "", "", "", -1, "UI_CWD_FirstInfo_037"),
			new WindowMessageTableRecord(157, "ModeSelectFirst", 0, 1, 2, "でらっくすパスや撮影はコチラから！", "", "", "", -1, "UI_CWD_FirstInfo_041"),
			new WindowMessageTableRecord(158, "TicketConnectServer", 0, 1, 4, "", "", "チケット購入処理中です", "", -1, ""),
			new WindowMessageTableRecord(159, "TicketConnectFailed", 1, 1, 3, "", "", "チケットの購入に失敗しました\nチケットを使用しないでゲームを開始します", "", -1, ""),
			new WindowMessageTableRecord(160, "ModeSelectWhichOneTimeOut", 1, 1, 3, "", "", "時間内に確定されなかったため、\nエントリーを取り消します", "", -1, ""),
			new WindowMessageTableRecord(161, "EntryNoticeDataMigration", 0, 1, 0, "INFORMATION", "", "この後エントリー受付画面に戻ります。\n\n【新規Aimeとして使用する場合】\n再度タッチし、ユーザーデータ作成に進んでください。\n\n【データ移行先として使用する場合】\nタッチせずにアクセスコードボタンを押してください。\nアクセスコード確認後、データ移行を行ってください。\n", "", -1, ""),
			new WindowMessageTableRecord(162, "PlayRulesMessage", 0, 1, 5, "maimai でらっくす\u3000プレイ規約", "", "<align=\"center\">「同意する」を選択すると、</align>\n<align=\"center\">下記URLのプレイ規約に同意したものとみなします。</align>\n\n<align=\"center\">プレイ規約詳細は公式サイトをご確認ください。</align>\n\n<align=\"center\">maimai でらっくす公式サイト\u3000プレイ規約ページ</align>\n<align=\"center\">https://maimai.sega.jp/play/rule/</align>", "", -1, "UI_CWD_FirstInfo_BAN_QRcode"),
			new WindowMessageTableRecord(163, "BanWarning", 1, 1, 3, "INFORMATION", "", "本Aimeに紐づくユーザーデータに弊社プレイ規約に\n抵触する疑いのあるデータが存在しています\n\n今後このようなデータが存在する場合、\n本Aimeは使用できなくなりますのでご注意ください", "", -1, ""),
			new WindowMessageTableRecord(164, "BanExecution", 1, 1, 3, "INFORMATION", "", "本Aimeに紐づくユーザーデータに\n弊社プレイ規約に抵触するデータが存在しているため、\n本Aimeは使用できません", "", -1, ""),
			new WindowMessageTableRecord(165, "SeasonStartPointGet", 0, 1, 2, "INFORMATION", "", "", "", -1, "UI_CWD_FirstInfo_042"),
			new WindowMessageTableRecord(166, "QuickRetry2Second", 1, 1, 3, "", "", "クイックリトライ入力中!!\n２秒後、プレイを終了します", "", -1, ""),
			new WindowMessageTableRecord(167, "QuickRetry1Second", 1, 1, 3, "", "", "クイックリトライ入力中!!\n１秒後、プレイを終了します", "", -1, ""),
			new WindowMessageTableRecord(168, "SelectionMusicFirst", 0, 1, 3, "新カテゴリ追加！\n", "", "あなたにぴったりの楽曲をオススメする\n「あなたの選曲から」カテゴリが登場！\nまだ見ぬ推し曲が見つかるかも...？\n", "", -1, ""),
			new WindowMessageTableRecord(169, "RateMusicFirst", 0, 1, 3, "新カテゴリ追加！\n", "", "レーティングが近いプレイヤーの得意曲からオススメする\n「あなたの実力から」カテゴリが登場！\nさらなる高みを目指して挑戦してみよう！\n", "", -1, ""),
			new WindowMessageTableRecord(170, "InfinityRegionFirst", 0, 1, 3, "INFORMATION", "", "このちほーはエンドレスに走れるちほーです\n先に他のちほー完走を目指しましょう！", "", -1, ""),
			new WindowMessageTableRecord(171, "UnlockUtage", 0, 1, 3, "宴会場カテゴリ追加！", "", "トンデモ譜面が勢ぞろい！\nみんなで盛り上がっちゃおう！\n\n※でらっくすRATINGやトータルスコアに影響しません。", "", -1, ""),
			new WindowMessageTableRecord(172, "PhotoShootSelect", 0, 1, 3, "アイコン撮影", "", "写真を撮ってアイコンにするよ。\n上画面のプロフィールをカスタマイズしよう！\n\nアイコン撮影を行いますか？", "", -1, ""),
			new WindowMessageTableRecord(173, "LegendSeasonAppear", 0, 1, 2, "ボスオトモダチの出現を待とう！", "", "", "", -1, "UI_CWD_FirstInfo_043"),
			new WindowMessageTableRecord(174, "BuyItem", 0, 1, 4, "", "", "アイテムを交換しました！", "", -1, ""),
			new WindowMessageTableRecord(175, "Mission", 0, 1, 2, "ウィークリーミッションはコチラから！", "", "", "", -1, "UI_CWD_FirstInfo_044"),
			new WindowMessageTableRecord(176, "GetMileFirst", 0, 1, 3, "maiマイルの集め方", "", "ミッションをクリアしてマイルを集めよう！\nフレンドがログインしているとボーナスももらえるよ！", "", -1, ""),
			new WindowMessageTableRecord(177, "AddFavoriteMusic", 0, 1, 3, "", "", "お気に入り楽曲に登録しました！", "", 500, ""),
			new WindowMessageTableRecord(178, "KaleidxScopeConfirm", 0, 1, 3, "", "", "特別なコースに挑戦する上級者向けモードです。\n本当にカレイドスコープを開始しますか？", "", -1, ""),
			new WindowMessageTableRecord(179, "GetKaleidxScopePrism", 0, 2, 3, "", "", "フラグメントを手に入れました", "", -1, ""),
			new WindowMessageTableRecord(180, "KaleidxScopeConfirm2P", 0, 1, 3, "", "", "特別なコースに挑戦する上級者向けモードです。\n本当にカレイドスコープを開始しますか？\n\n※エントリー後にプレイ可能なコースがない場合は\nノーマルモードに移行します", "", -1, ""),
			new WindowMessageTableRecord(181, "KaleidxScopeToNormal", 0, 1, 3, "", "", "ノーマルモードに移行します", "", -1, ""),
			new WindowMessageTableRecord(182, "DummyMessageAfterEventMovie", 0, 1, 3, "", "", "イベントムービー再生後のメッセージです。\nこの文章は上書きされて表示されません。", "", -1, ""),
			new WindowMessageTableRecord(183, "QuickRetryNG", 1, 1, 3, "", "", "残り時間の都合上\r\nクイックリトライはできません", "", -1, ""),
			new WindowMessageTableRecord(184, "NationalDataFirst", 0, 1, 2, "ライバルや全国のプレイヤーに挑戦しよう！", "", "", "", -1, "UI_CWD_FirstInfo_046"),
			new WindowMessageTableRecord(185, "CircleGenreFirst", 0, 1, 2, "サークルカテゴリが登場！", "", "", "", -1, "UI_CWD_FirstInfo_047")
		};

		public static bool IsActive(this WindowMessageID self)
		{
			if (self >= WindowMessageID.EntryConfirmGuest && self < WindowMessageID.End)
			{
				return self != WindowMessageID.EntryConfirmGuest;
			}
			return false;
		}

		public static bool IsValid(this WindowMessageID self)
		{
			if (self >= WindowMessageID.EntryConfirmGuest)
			{
				return self < WindowMessageID.End;
			}
			return false;
		}

		public static void Clamp(this WindowMessageID self)
		{
			if (self < WindowMessageID.EntryConfirmGuest)
			{
				self = WindowMessageID.EntryConfirmGuest;
			}
			else if ((int)self >= GetEnd())
			{
				self = (WindowMessageID)GetEnd();
			}
		}

		public static int GetEnd(this WindowMessageID self)
		{
			return GetEnd();
		}

		public static WindowMessageID FindID(string enumName)
		{
			for (WindowMessageID windowMessageID = WindowMessageID.EntryConfirmGuest; windowMessageID < WindowMessageID.End; windowMessageID++)
			{
				if (windowMessageID.GetEnumName() == enumName)
				{
					return windowMessageID;
				}
			}
			return WindowMessageID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static WindowKindID GetKind(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Kind;
			}
			return WindowKindID.Invalid;
		}

		public static WindowPositionID GetPosition(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Position;
			}
			return WindowPositionID.Invalid;
		}

		public static WindowSizeID GetSize(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Size;
			}
			return WindowSizeID.Invalid;
		}

		public static string GetTitle(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Title;
			}
			return "";
		}

		public static string GetTitleEx(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].TitleEx;
			}
			return "";
		}

		public static string GetName(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}

		public static int GetLifetime(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Lifetime;
			}
			return 0;
		}

		public static string GetFileName(this WindowMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].FileName;
			}
			return "";
		}
	}
}
