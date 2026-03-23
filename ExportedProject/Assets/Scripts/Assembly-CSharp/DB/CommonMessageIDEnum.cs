namespace DB
{
	public static class CommonMessageIDEnum
	{
		private static readonly CommonMessageTableRecord[] records = new CommonMessageTableRecord[306]
		{
			new CommonMessageTableRecord(0, "Reset", "上画面情報すべてをリセットし、非表示にする", ""),
			new CommonMessageTableRecord(1, "Music_SetActive", "楽曲情報の表示設定", ""),
			new CommonMessageTableRecord(2, "Music_SetData", "楽曲情報の設定", ""),
			new CommonMessageTableRecord(3, "Music_SetGameData", "ゲームスコアを設定する", ""),
			new CommonMessageTableRecord(4, "User_SetActive", "ユーザー情報の表示設定", ""),
			new CommonMessageTableRecord(5, "User_SetData", "ユーザー情報を設定する", ""),
			new CommonMessageTableRecord(6, "User_SetTeamData", "ユーザーチーム情報の設定", ""),
			new CommonMessageTableRecord(7, "Chara_SetActive", "キャラクターセットの表示設定", ""),
			new CommonMessageTableRecord(8, "Chara_SetSlot", "キャラクターセットのスロットに情報を設定する", ""),
			new CommonMessageTableRecord(9, "Chara_SetTeamSlot", "キャラクターセットのチームスロットに情報を設定する", ""),
			new CommonMessageTableRecord(10, "Track_SetActive", "トラック数表示設定", ""),
			new CommonMessageTableRecord(11, "Track_SetTrackNum", "トラック数の情報を設定する", ""),
			new CommonMessageTableRecord(12, "Classic_SET", "クラシックモードの表示設定", ""),
			new CommonMessageTableRecord(13, "GameMode_Set", "ゲームモード開始終了の通知", ""),
			new CommonMessageTableRecord(14, "CreditMain", "クレジット情報をメインモニターに表示", ""),
			new CommonMessageTableRecord(15, "CreditSub", "クレジット情報をサブモニターに表示", ""),
			new CommonMessageTableRecord(16, "ReplaceUserIcon", "ユーザーアイコンを適応する", ""),
			new CommonMessageTableRecord(17, "Entry_InfoAime", "Aime対応カードまたは対応携帯電話を\nタッチしてください", ""),
			new CommonMessageTableRecord(18, "Entry_InfoCoin", "コインをいれてください", ""),
			new CommonMessageTableRecord(19, "Entry_InfoButton", "ボタンをおしてください", ""),
			new CommonMessageTableRecord(20, "Entry_InfoNotes", "プレイする画面で操作してください", ""),
			new CommonMessageTableRecord(21, "Entry_InfoMoreCoin", "コインを追加してください", ""),
			new CommonMessageTableRecord(22, "Entry_OnePlayer", "1Pモードでスタート", ""),
			new CommonMessageTableRecord(23, "Entry_TwoPlayer", "2Pモードでスタート", ""),
			new CommonMessageTableRecord(24, "Entry_Freedom", "フリーダムモードでスタート", ""),
			new CommonMessageTableRecord(25, "Entry_TimeSkip", "タイムスキップボタンを長押しで受付終了します", ""),
			new CommonMessageTableRecord(26, "Tutorial_Long_Intro_01", "やっほーボクは「でらっくま」\nmaimaiのあそびかたを説明するマイ♪", ""),
			new CommonMessageTableRecord(27, "Turotial_Tap_01", "まずは<size=30><color=#FF5668FF>タップノーツ！</color></size>", ""),
			new CommonMessageTableRecord(28, "Turotial_Tap_02", "判定ラインに重なったときに\n<size=30><color=#FF5668FF>ボタンか画面を</color></size>叩くマイ！", ""),
			new CommonMessageTableRecord(29, "Turotial_Tap_03", "タップノーツには\n色々種類があるけど・・・", ""),
			new CommonMessageTableRecord(30, "Turotial_Tap_04", "全部タイミングよく叩けばOKだよ", ""),
			new CommonMessageTableRecord(31, "Tutorial_LetsPlay", "<size=30>やってみるマ～イ！</size>", ""),
			new CommonMessageTableRecord(32, "Turotial_Each_01", "そうそうノーツが２コ同じタイミングで\n出てくる時があるマイ", ""),
			new CommonMessageTableRecord(33, "Turotial_Each_02", "そんな時は両手でそれぞれ\nノーツを叩いてみるマイ！", ""),
			new CommonMessageTableRecord(34, "Turotial_Hold_01", "つぎは<size=30><color=#FF5668FF>ホールドノーツ！</color></size>", ""),
			new CommonMessageTableRecord(35, "Turotial_Hold_02", "この長細いノーツが判定ラインに重なってから\nなくなるまで<color=#FF5668FF><size=30>押したまま</color></size>にするマ～イ！", ""),
			new CommonMessageTableRecord(36, "Turotial_Slide_01", "つぎは<size=30><color=#FF5668FF>スライドノーツ！</color></size>", ""),
			new CommonMessageTableRecord(37, "Turotial_Slide_02", "ノーツを叩くまでは\n<size=30><color=#FF5668FF>タップノーツと一緒</color></size>マイ", ""),
			new CommonMessageTableRecord(38, "Turotial_Slide_03", "そこから一拍あけて\n<size=30><color=blue>☆</color><color=#FF5668FF>の移動に合わせて画面をなぞる</color></size>マイ！", ""),
			new CommonMessageTableRecord(39, "Turotial_Slide_04", "<size=30><color=blue>☆</color><color=#FF5668FF>を叩いたあとになぞる！</color></size>\nを覚えるマイ♪", ""),
			new CommonMessageTableRecord(40, "Turotial_TouchTap_01", "つぎは<size=30><color=#FF5668FF>タッチノーツ！</color></size>", ""),
			new CommonMessageTableRecord(41, "Turotial_TouchTap_02", "シャッターみたいなのが閉じたタイミングで\n<size=30><color=#FF5668FF>画面を直接ターッチ！</color></size>", ""),
			new CommonMessageTableRecord(42, "Turotial_TouchHold_01", "つぎで最後マイ！\n<size=30><color=#FF5668FF>タッチホールドノーツ！</color></size>", ""),
			new CommonMessageTableRecord(43, "Turotial_TouchHold_02", "タッチしたまま<size=30><color=#FF5668FF>ノーツが消えるまで</color>\n<color=#FF5668FF>押したまま</color></size>にするマイ！", ""),
			new CommonMessageTableRecord(44, "Tutorial_End_01", "これでノーツの説明はオシマイ\n<size=30>おつかれマ～イ♪</size>", ""),
			new CommonMessageTableRecord(45, "Tutorial_End_02", "じゃあクリア目指してがんばってマイ！\n<size=30>いってらっしゃいマ～イ♪</size>", ""),
			new CommonMessageTableRecord(46, "Tutorial_Short_Intro_01", "やっほーボクは「でらっくま」\nmaimaiの新しい要素を説明するマイ♪", ""),
			new CommonMessageTableRecord(47, "Tutorial_Ex_01", "<size=30><color=#FF5668FF>EXノーツが追加！</color></size>\nGOOD判定でもPERFECT扱いになるマイ♪", ""),
			new CommonMessageTableRecord(48, "Tutorial_NewHold_02", "<size=26><color=#FF5668FF>ノーツ終わりを押したままでも大丈夫</color></size>\nになったマイ！\n途中で離しても押し直しもできるマ～イ♪", ""),
			new CommonMessageTableRecord(49, "NewUserName", "ようこそ！", ""),
			new CommonMessageTableRecord(50, "GuestUserName", "ＧＵＥＳＴ", ""),
			new CommonMessageTableRecord(51, "DefaultUserName", "ｍａｉｍａｉ", ""),
			new CommonMessageTableRecord(52, "Scroll_Map_Select", "進めたいちほーを選択してね\u3000\u3000\u3000ちほーごとの つあーメンバーやコレクション、楽曲をGETできるよ！", ""),
			new CommonMessageTableRecord(53, "Scroll_Character_Select", "セットする つあーメンバーを選んでね\u3000\u3000\u3000「とくい」な つあーメンバーだとたくさん進みやすいよ", ""),
			new CommonMessageTableRecord(54, "Scroll_Category_Select", "楽曲を探したいカテゴリを選択してね\u3000\u3000\u3000↑の楽曲が入っているよ\u3000\u3000\u3000<color=#51bcf3><sprite name=left_arrow_w></color> <color=#ff4100><sprite name=right_arrow_w></color>ボタンでカテゴリ・ソートの設定変更ができるよ", ""),
			new CommonMessageTableRecord(55, "Scroll_Music_Select", "プレイしたい楽曲を選択してね\u3000\u3000\u3000<color=#51bcf3><sprite name=left_arrow_w></color> <color=#ff4100><sprite name=right_arrow_w></color>ボタンでカテゴリ・ソートの設定変更ができるよ\u3000\u3000\u3000でらっくす／スタンダードが両方ある楽曲は2番7番を同時押しで譜面を切り替えられるよ", ""),
			new CommonMessageTableRecord(56, "Scroll_Category_Sort_Setting", "探したい楽曲に合わせてカテゴリとソートを設定してみてね", ""),
			new CommonMessageTableRecord(57, "Scroll_Level_Select_Normal", "難易度を選択してね\u3000\u3000\u3000楽曲を変えたい時は、もどるボタンを押してね", ""),
			new CommonMessageTableRecord(58, "Scroll_Level_Select_Otomodachi", "難易度を選択してね\u3000\u3000\u3000オトモダチ対戦相手より低い難易度を選択すると、オトモダチ対戦にはならないよ", ""),
			new CommonMessageTableRecord(59, "Scroll_Play_Setting", "オプションの設定OK？\u3000\u3000\u3000ヘッドホンボリュームも変えれるよ\u3000\u3000\u3000準備できたらトラックスタートボタンを押してね", ""),
			new CommonMessageTableRecord(60, "Scroll_Option", "まずはスピードをチェック！\u3000\u3000\u3000プレビューを見ながら色々なオプションを設定してみてね", ""),
			new CommonMessageTableRecord(61, "Scroll_Collection_Top", "セットしたいコレクションを選択してね\u3000\u3000\u3000今回GETしたコレクションには「NEW」が付いているよ", ""),
			new CommonMessageTableRecord(62, "Scroll_Collection_Icon", "セットしたいアイコンを選択してね\u3000\u3000\u3000セットしたら上画面をチェック！", ""),
			new CommonMessageTableRecord(63, "Scroll_Collection_Nameplate", "セットしたいネームプレートを選択してね\u3000\u3000\u3000セットしたら上画面をチェック！", ""),
			new CommonMessageTableRecord(64, "Scroll_Collection_Title", "セットしたい称号を選択してね\u3000\u3000\u3000セットしたら上画面をチェック！", ""),
			new CommonMessageTableRecord(65, "Scroll_Collection_Partner", "セットしたいパートナーを選択してね", ""),
			new CommonMessageTableRecord(66, "Scroll_Collection_Frame", "セットしたいフレームを選択してね\u3000\u3000\u3000セットしたら上画面をチェック！", ""),
			new CommonMessageTableRecord(67, "UnderServerMaintenance", "メンテナンスのため\nプレイ受付は終了しています。", ""),
			new CommonMessageTableRecord(68, "AimeOffline", "ただいま、Aimeを使ってプレイはできません\nゲストプレイのみ受け付けています", ""),
			new CommonMessageTableRecord(69, "MapSelect_DecisionSerif", "に決定マイ", ""),
			new CommonMessageTableRecord(70, "MapSelect_CloseMap", "[ちほー名]を進むと\n行けるようになるマイ！", ""),
			new CommonMessageTableRecord(71, "MapSelect_CloseReplaceName", "[ちほー名]", ""),
			new CommonMessageTableRecord(72, "MapSelect_UnknownMapName", "？？？？ちほー", ""),
			new CommonMessageTableRecord(73, "MapSelect_To", "  まで", ""),
			new CommonMessageTableRecord(74, "MusicSelectConnectNG_Freedom", "フリーダムモードのため\n店内マッチングはできません", ""),
			new CommonMessageTableRecord(75, "MusicSelectConnectNG_Ghost", "オトモダチ対戦楽曲のため\n店内マッチングはできません", ""),
			new CommonMessageTableRecord(76, "MusicSelectConnectNG_Single", "シングル設定により\n店内マッチングはできません ", ""),
			new CommonMessageTableRecord(77, "MusicSelectVsUpperDifficulty", "適正難易度より難しいよ", ""),
			new CommonMessageTableRecord(78, "MusicSelectVsLowerDifficulty", "適正難易度以下のため「クラスポイント」に反映されません", ""),
			new CommonMessageTableRecord(79, "CodeReadBoostDate", "ブースト期限", ""),
			new CommonMessageTableRecord(80, "CodeReadBoostDateAt", "まで", ""),
			new CommonMessageTableRecord(81, "CodeReadBoostOutOfDate", "このカードは期限外です", ""),
			new CommonMessageTableRecord(82, "CodeReadNotUsed", "このカードは使用できません", ""),
			new CommonMessageTableRecord(83, "CodeReadThisCardUse", "このカードを使用しますか？", ""),
			new CommonMessageTableRecord(84, "CodeReadPromoCodeUnmatch", "プロモーションコードが一致しません", ""),
			new CommonMessageTableRecord(85, "CodeReadNotBuy", "このカードは購入されていません", ""),
			new CommonMessageTableRecord(86, "CodeReadAllreadyRelease", "すでに解放されています", ""),
			new CommonMessageTableRecord(87, "ResultKumaMessage01", "クリアおめでとマ～イ！", ""),
			new CommonMessageTableRecord(88, "ResultKumaMessage02", "すごいマイ！", ""),
			new CommonMessageTableRecord(89, "ResultKumaMessage03", "やったマーイ！", ""),
			new CommonMessageTableRecord(90, "ResultKumaMessage04", "おめでとマイ～♪", ""),
			new CommonMessageTableRecord(91, "ResultKumaMessage05", "いけてるマイ♪", ""),
			new CommonMessageTableRecord(92, "CollectionNum", "獲得数", ""),
			new CommonMessageTableRecord(93, "CollectionTotalNum", "総獲得数", ""),
			new CommonMessageTableRecord(94, "Entry_OldSrvDisconnect", "現在、Aimeの新規作成と引き継ぎはできません", ""),
			new CommonMessageTableRecord(95, "MusicSelectGhostPlayTime", "プレイ日時", ""),
			new CommonMessageTableRecord(96, "MusicSelectGhostPllayDefaultTime", "----/--/-- --:--", ""),
			new CommonMessageTableRecord(97, "MusicSelectGhostInfo", "全国のオトモダチと対戦！", ""),
			new CommonMessageTableRecord(98, "MusicSelectOptionMenuSpeed", "スピード：", ""),
			new CommonMessageTableRecord(99, "MusicSelectOptionMenuMirror", "ミラー：", ""),
			new CommonMessageTableRecord(100, "MusicSelectOptionMenuTrackSkip", "トラックスキップ：", ""),
			new CommonMessageTableRecord(101, "CommonCredits", "CREDIT(S)  ", ""),
			new CommonMessageTableRecord(102, "CommonFreePlay", "FREE PLAY", ""),
			new CommonMessageTableRecord(103, "SystemGood", "GOOD", ""),
			new CommonMessageTableRecord(104, "SystemBad", "BAD", ""),
			new CommonMessageTableRecord(105, "SystemCheck", "CHECK", ""),
			new CommonMessageTableRecord(106, "SystemNa", "N/A", ""),
			new CommonMessageTableRecord(107, "SystemWarn", "WARN", ""),
			new CommonMessageTableRecord(108, "SystemDupli", "(DUPLI)", ""),
			new CommonMessageTableRecord(109, "PlInfomationLeft", "強くたたかないでね", ""),
			new CommonMessageTableRecord(110, "PlInfomationRight", "強くなぞらないでね", ""),
			new CommonMessageTableRecord(111, "GetWindowMusic", "新しい楽曲が遊べるようになりました！", ""),
			new CommonMessageTableRecord(112, "GetWindowMusicUnlock", "楽曲が解禁されました！", ""),
			new CommonMessageTableRecord(113, "GetWindowMusicTrans", "楽曲伝導！遊べるようになりました！", ""),
			new CommonMessageTableRecord(114, "GetWindowChara", "新しいメンバーが加わりました！", ""),
			new CommonMessageTableRecord(115, "GetWindowGhost", "※一定の期間でいなくなる事があります", ""),
			new CommonMessageTableRecord(116, "GetWindowGhostTitle", "一緒に遊ぶとちほーがたくさん進むよ！", ""),
			new CommonMessageTableRecord(117, "GetWindowIsland", "新しいちほーに行けるみたい！後で見てみよう！", ""),
			new CommonMessageTableRecord(118, "GetWindowCollection", "新しいコレクションを獲得しました！", ""),
			new CommonMessageTableRecord(119, "CharaSetNormal", "いれかえたいメンバーを\nタッチしてね", ""),
			new CommonMessageTableRecord(120, "CharaSetNewCommer", "新しいメンバーを\nセットする場所をタッチしてね", ""),
			new CommonMessageTableRecord(121, "Entry_QRMessage", "2次元バーコードから\nAimeサービスサイトに登録を行ってください\n", ""),
			new CommonMessageTableRecord(122, "Entry_AccessCodeMessage", "2次元バーコードから\nAimeサービスサイトに登録を行ってください", ""),
			new CommonMessageTableRecord(123, "Entry_AccessCodeMessage1", "2次元バーコードは他人に使われないようにご注意ください\n", ""),
			new CommonMessageTableRecord(124, "ErrorIDTitle", "1.エラー番号", ""),
			new CommonMessageTableRecord(125, "ErrorMessageTitle", "2.エラー名称", ""),
			new CommonMessageTableRecord(126, "ErrorDateTitle", "3.発生日時", ""),
			new CommonMessageTableRecord(127, "MusicSelectEnableMatch", "募集可能!", ""),
			new CommonMessageTableRecord(128, "MusicSelectDisableMatch", "シングル設定により\n店内マッチングはできません ", ""),
			new CommonMessageTableRecord(129, "MusicSelectMatchEntry", "募集しています", ""),
			new CommonMessageTableRecord(130, "MusicSelectMatchSetup", "準備中", ""),
			new CommonMessageTableRecord(131, "MusicSelectMatchSet", "準備OK!", ""),
			new CommonMessageTableRecord(132, "MusicSelectOptionBasic", "BASIC向け\nおすすめ設定", ""),
			new CommonMessageTableRecord(133, "MusicSelectOptionAdvanced", "ADVANCED向け\nおすすめ設定", ""),
			new CommonMessageTableRecord(134, "MusicSelectOptionExpert", "EXPERT向け\nおすすめ設定", ""),
			new CommonMessageTableRecord(135, "MusicSelectOptionCustom", "詳細設定", ""),
			new CommonMessageTableRecord(136, "MusicSelectOptionBasicInfo", "BASICをプレイする人に\nおすすめの設定です", ""),
			new CommonMessageTableRecord(137, "MusicSelectOptionAdvancedInfo", "ADVANCEDをプレイする人に\nおすすめの設定です", ""),
			new CommonMessageTableRecord(138, "MusicSelectOptionExpertInfo", "EXPERTをプレイする人に\nおすすめの設定です", ""),
			new CommonMessageTableRecord(139, "MusicSelectOptionCustomInfo", "オプションごとに\n設定可能です", ""),
			new CommonMessageTableRecord(140, "MusicSelectOptionVol", "「＋ボタン」「ーボタン」で調整してください", ""),
			new CommonMessageTableRecord(141, "PhotoEditTouchZoom", "画面タッチで拡大を終了します", ""),
			new CommonMessageTableRecord(142, "SimpleSettingStartThisData", "このデータで始めます", ""),
			new CommonMessageTableRecord(143, "SimpleSettingHeadphoneVol", "ヘッドホン音量設定", ""),
			new CommonMessageTableRecord(144, "SimpleSettingCheckPreview", "プレビューでカメラの位置をチェック！\n撮影ボタンを押したら３秒後に撮影するよ", ""),
			new CommonMessageTableRecord(145, "SimpleSettingCheckCamera", "カメラを見てポーズをとろう！", ""),
			new CommonMessageTableRecord(146, "TutorialSelectNew", "はじめての人はコッチ！", ""),
			new CommonMessageTableRecord(147, "TutorialSelectBasic", "あそんだことある人はコッチ！", ""),
			new CommonMessageTableRecord(148, "LoginBonusInfo", "パートナーをゲットしました\nコレクションカスタムでセットできるよ！", ""),
			new CommonMessageTableRecord(149, "TournamentInfo_1", "オンライン予選開催中！！\n", ""),
			new CommonMessageTableRecord(150, "TournamentInfo_2", "エリア大会開催中！！\n", ""),
			new CommonMessageTableRecord(151, "TournamentInfo_3", "頂点決戦開催中！！\n", ""),
			new CommonMessageTableRecord(152, "ChallengeInfoAssignmentTitle", "課題曲出現！", ""),
			new CommonMessageTableRecord(153, "ChallengeInfoAssignmentMessage01", "課題曲に挑戦して楽曲をGETしよう！", ""),
			new CommonMessageTableRecord(154, "ChallengeInfoAssignmentMessage02", "課題曲をクリアしないとちほーの進行はできません", ""),
			new CommonMessageTableRecord(155, "ChallengeInfoPerfectTitle", "パーフェクトチャレンジ出現", ""),
			new CommonMessageTableRecord(156, "ChallengeInfoPerfectMessage01", "パーフェクトチャレンジに挑戦して楽曲をGETしよう！", ""),
			new CommonMessageTableRecord(157, "ChallengeInfoPerfectMessage02", "パーフェクトチャレンジ楽曲はライフが設定され\nプレイの結果によっては楽曲が途中で終了します", ""),
			new CommonMessageTableRecord(158, "MapResultInfoChallenge01", "パーフェクトチャレンジをクリアしよう！", ""),
			new CommonMessageTableRecord(159, "MapResultInfoChallenge02", "ルールがやさしくなるまで\u3000あと[残り]日", ""),
			new CommonMessageTableRecord(160, "MapResultInfoChallenge02Replace", "[残り]", ""),
			new CommonMessageTableRecord(161, "MapResultInfoStageFailed", "ちほーを進むにはパーフェクトチャレンジをクリアする必要があります", ""),
			new CommonMessageTableRecord(162, "MapResultInfoTask01", "課題曲をクリアしよう！", ""),
			new CommonMessageTableRecord(163, "MapResultInfoTask02", "ちほーを進むには課題曲をクリアする必要があります", ""),
			new CommonMessageTableRecord(164, "TransmissionMusic", "一緒に伝導楽曲を遊んで楽曲を伝導しよう！", ""),
			new CommonMessageTableRecord(165, "RegionalSelectCountMusic", "次の楽曲まであと", ""),
			new CommonMessageTableRecord(166, "RegionalSelectCountCollection", "コレクション獲得まであと", ""),
			new CommonMessageTableRecord(167, "RegionalSelectTotalDistancce", "ちほー累計距離", ""),
			new CommonMessageTableRecord(168, "RegionalSelectEvent", "イベント開催中！", ""),
			new CommonMessageTableRecord(169, "ExtraInfoBoss", "譜面ボーイズと勝負！", ""),
			new CommonMessageTableRecord(170, "ExtraInfoSpecialBoss", "ボスに勝利して伝導楽曲をゲット！", ""),
			new CommonMessageTableRecord(171, "GhostJumpText", "オトモダチ対戦\n対象楽曲", ""),
			new CommonMessageTableRecord(172, "GhostReturnText", "通常楽曲選択に\n戻るよ！", ""),
			new CommonMessageTableRecord(173, "UnlockMusicTransmission", "楽曲伝導！遊べるようになりました！", ""),
			new CommonMessageTableRecord(174, "UnlockMusicScoreRanking", "大会専用楽曲を獲得しました！", ""),
			new CommonMessageTableRecord(175, "UnlockMusicCollection", "楽曲を獲得しました！", ""),
			new CommonMessageTableRecord(176, "LoginBonusStmp", "1日1個スタンプを押すよ！\n2人で遊ぶともう1個押せるよ！", ""),
			new CommonMessageTableRecord(177, "LoginBonusCharacterSelect", "ゲットしたい報酬の[すたんぷカード]を選ぼう!", ""),
			new CommonMessageTableRecord(178, "MusicSelectConnectNG_Challenge", "パーフェクトチャレンジ楽曲のため店内マッチングはできません。", ""),
			new CommonMessageTableRecord(179, "MusicSelectConnectNG_Course", "段位認定のため店内マッチングはできません。", ""),
			new CommonMessageTableRecord(180, "GetTicket", "チケットを獲得しました", ""),
			new CommonMessageTableRecord(181, "SettingWindowDXPass", "ONにするとでらっくすパスの読み込みができます\nでらっくすパスはカードメイカーで購入できます", ""),
			new CommonMessageTableRecord(182, "SettingWindowIconPhoto", "アイコンの撮影をします", ""),
			new CommonMessageTableRecord(183, "SettingWindowMemberEdit", "ONにするとつあーメンバー編成ができます\nOFFの場合、おまかせでメンバーをセットします", ""),
			new CommonMessageTableRecord(184, "SettingWindowPlayPhoto", "楽曲プレイ終了後に記念撮影をします", ""),
			new CommonMessageTableRecord(185, "SettingWindowNextTime", "次回プレイ時に適用", ""),
			new CommonMessageTableRecord(186, "SettingWindowHeadPhoneVolume", "「＋ボタン」「ーボタン」で音量の調整ができます", ""),
			new CommonMessageTableRecord(187, "CourseDaniInfo", "<color=#FFFF><size=100%><sprite name=DNM></size></color>LIFEがなくなっても遊べますが、段位は不合格になります", ""),
			new CommonMessageTableRecord(188, "CourceShinDaniInfo", "<color=#FFFF><size=100%><sprite name=DNM></size></color>LIFEがなくなったら、ゲーム終了！", ""),
			new CommonMessageTableRecord(189, "CourseLeftLife", "残りライフ", ""),
			new CommonMessageTableRecord(190, "PhotoShootMessage", "プレビューでカメラの位置をチェック！\n撮影ボタンを押したら３秒後に撮影するよ", ""),
			new CommonMessageTableRecord(191, "PhotoShootCountDown", "カメラを見てポーズをとろう！", ""),
			new CommonMessageTableRecord(192, "CourseModeDani", "LIFEを残したまま4曲クリアできたら段位獲得！", ""),
			new CommonMessageTableRecord(193, "CourseModeShinDani", "真のmaimai力を追求しよう！", ""),
			new CommonMessageTableRecord(194, "CourseModeRandom", "運も実力のうち！運試しの段位認定！", ""),
			new CommonMessageTableRecord(195, "EntryTimeOutCredit", "タイトルに戻ります\nコインが残っています！", ""),
			new CommonMessageTableRecord(196, "EntryTimeOut", "タイトルに戻ります", ""),
			new CommonMessageTableRecord(197, "ModeSelectDecide", "決定ボタンを押すと次へ進みます", ""),
			new CommonMessageTableRecord(198, "ModeSelectEntryWait", "しばらくお待ちください", ""),
			new CommonMessageTableRecord(199, "TicketMiniFree", "ちほー進行{0}倍", ""),
			new CommonMessageTableRecord(200, "TicketMiniFreeConditions", "{0}枚所持", ""),
			new CommonMessageTableRecord(201, "TicketMiniChara", "つあメンレベルアップ{0}倍", ""),
			new CommonMessageTableRecord(202, "TicketMiniEventConditions", "あと{0}日", ""),
			new CommonMessageTableRecord(203, "TicketMiniPaid01", "ちほー進行{0}倍", ""),
			new CommonMessageTableRecord(204, "TicketMiniPaid02", "xxx使わなくなったxxxちほー進行3倍", ""),
			new CommonMessageTableRecord(205, "TicketBigFree", "ちほー進行{0}倍チケット", ""),
			new CommonMessageTableRecord(206, "TicketBigFreeInfo", "移動距離とキャラクターレベルに倍率がかかるチケットです", ""),
			new CommonMessageTableRecord(207, "TicketBigFreeConditions", "最大5枚まで所持できます。6枚目以降は破棄されます", ""),
			new CommonMessageTableRecord(208, "TicketBigEvent", "ちほー進行{0}倍チケット", ""),
			new CommonMessageTableRecord(209, "TicketBigEventInfo", "移動距離に倍率がかかるチケットです", ""),
			new CommonMessageTableRecord(210, "TicketBigLink", "SPECIALチケット", ""),
			new CommonMessageTableRecord(211, "TicketBigLinkConditions", "このチケットは午前4時に所持数がリセットされます", ""),
			new CommonMessageTableRecord(212, "TicketBigPaid01", "ちほー進行{0}倍チケット", ""),
			new CommonMessageTableRecord(213, "TicketBigPaid02", "xxx使わなくなったxxxちほー進行3倍チケット", ""),
			new CommonMessageTableRecord(214, "TicketBigPaidInfo", "移動距離とキャラクターレベルに倍率がかかるチケットです", ""),
			new CommonMessageTableRecord(215, "CreditInsertCoin", "クレジット必要です", ""),
			new CommonMessageTableRecord(216, "EventResultMessage", "<color=#229AE1><sprite index=17></color> <color=#F32A1F><sprite index=20></color> 長押しで大会リザルトを終了します", ""),
			new CommonMessageTableRecord(217, "LoginBonusAskPartnerSet", "ゲットしたパートナーを\nすぐにセットしますか？", ""),
			new CommonMessageTableRecord(218, "LoginBonusPartnerSet", "セットしました！", ""),
			new CommonMessageTableRecord(219, "LoginBonusCannotGetTicketMax", "ちほー進行1.5倍チケットが\n所持上限に達しているため\n獲得できません", ""),
			new CommonMessageTableRecord(220, "LoginBonusReleaseNotesStandard", "スタンダード譜面が解禁されました！", ""),
			new CommonMessageTableRecord(221, "LoginBonusReleaseNotesDelux", "でらっくす譜面が解禁されました！", ""),
			new CommonMessageTableRecord(222, "FriendSeason", "シーズン", ""),
			new CommonMessageTableRecord(223, "FriendSeasonTotalSeasonPoint", "合計シーズンポイント", ""),
			new CommonMessageTableRecord(224, "FriendSeasonSPToGet", "[数値]SP到達で報酬GET！", ""),
			new CommonMessageTableRecord(225, "FriendSeasonRankToGet", "[数値]位以内で追加報酬GET!", ""),
			new CommonMessageTableRecord(226, "FriendSeasonReplaceNumber", "[数値]", ""),
			new CommonMessageTableRecord(227, "FriendSeasonRewardEarned", "ポイント報酬獲得済み！", ""),
			new CommonMessageTableRecord(228, "TicketCompensationForErrors", "前回、異常終了しました\n補填のため特典付与を行います", ""),
			new CommonMessageTableRecord(229, "RewardItemTypePartner", "パートナー", ""),
			new CommonMessageTableRecord(230, "RewardItemTypeCharacter", "つあーメンバー", ""),
			new CommonMessageTableRecord(231, "RewardItemTypeIcon", "アイコン", ""),
			new CommonMessageTableRecord(232, "RewardItemTypePlate", "ネームプレート", ""),
			new CommonMessageTableRecord(233, "RewardItemTypeFrame", "フレーム", ""),
			new CommonMessageTableRecord(234, "RewardItemTypeTitle", "称号", ""),
			new CommonMessageTableRecord(235, "RewardItemTypeMusicNew", "楽曲", ""),
			new CommonMessageTableRecord(236, "ChallengeInfoAssignmentMessage03", "課題曲に挑戦しよう！", ""),
			new CommonMessageTableRecord(237, "ChallengeInfoPerfectMessage03", "パーフェクトチャレンジに挑戦しよう！", ""),
			new CommonMessageTableRecord(238, "TrialNGbyEventMode", "大会モードのため\nお誘いプレイはできません", ""),
			new CommonMessageTableRecord(239, "TrialNGbyBothEntry", "二人プレイのため\nお誘いプレイはできません", ""),
			new CommonMessageTableRecord(240, "TrialNGbyGuestPlay", "ゲストプレイのため\nお誘いプレイはできません", ""),
			new CommonMessageTableRecord(241, "TrialNGbyGameMode", "現在のモードでは\nお誘いプレイはできません", ""),
			new CommonMessageTableRecord(242, "TrialNGbyPlayedToday", "本日お誘いプレイ済みのため\nお誘いプレイはできません", ""),
			new CommonMessageTableRecord(243, "LoginBonusScrollText", "スタンプをためると報酬がゲットできる！\u30001日1個スタンプを押すよ！", ""),
			new CommonMessageTableRecord(244, "TrialEnable", "有効", ""),
			new CommonMessageTableRecord(245, "TrialEnableBasic", "有効\n(BASIC)", ""),
			new CommonMessageTableRecord(246, "TrialEnableAdvanced", "有効\n(ADVANCED)", ""),
			new CommonMessageTableRecord(247, "TrialDisable", "無効", ""),
			new CommonMessageTableRecord(248, "TrialInfo", "お誘いプレイ有効", ""),
			new CommonMessageTableRecord(249, "TrialMessage01", "友達と一緒に\n楽曲を選ぼう！", ""),
			new CommonMessageTableRecord(250, "TrialMessage02", "まずは楽曲クリアを\n目指してみてね♪", ""),
			new CommonMessageTableRecord(251, "Entry_FelicaSiteAndQR_Title", "Aimeサービスサイトへの登録", ""),
			new CommonMessageTableRecord(252, "Entry_FelicaSiteAndQR", "登録しておくと機種変更や紛失・故障などの\nトラブル時にデータを引き継ぐことができます\n\n2次元バーコードから\nAimeサービスサイトへの登録が行えます", ""),
			new CommonMessageTableRecord(253, "ScoreAttackRankingInfoScore", "現在のスコア\u3000", ""),
			new CommonMessageTableRecord(254, "ScoreAttackRankingInfoRanking", "現在の順位:", ""),
			new CommonMessageTableRecord(255, "ScoreAttackRankingInfoRank", "位", ""),
			new CommonMessageTableRecord(256, "ScoreAttackRuleInfo1", "同クレジット内で遊んだ大会対象曲の達成率の合計がスコアになります。", ""),
			new CommonMessageTableRecord(257, "ScoreAttackRuleInfo2", "<color=#c98cf6ff>MASTER</color>以外の難易度を選んだ際は、楽曲の達成率に以下の減算が入ります。", ""),
			new CommonMessageTableRecord(258, "ScoreAttackRuleInfo3", "<color=#ff5a66ff>EXPERT</color>… -1.0000%     <color=#f8df3aff>ADVANCED</color>… -2.0000%     <color=#81d955ff>BASIC</color>… -3.0000%", ""),
			new CommonMessageTableRecord(259, "GenreSelectForPopular", "流行りの楽曲はコチラ！", ""),
			new CommonMessageTableRecord(260, "GenreSelectForYouTwo", "二人にぴったりの\n楽曲をオススメするよ！", ""),
			new CommonMessageTableRecord(261, "GenreSelectForYou", "さんにぴったりの\n楽曲をオススメするよ！", ""),
			new CommonMessageTableRecord(262, "GenreSelectForRating", "レーティングが近いプレイヤーの\n得意曲からオススメするよ！", ""),
			new CommonMessageTableRecord(263, "GenreChainCardClearTracks", "♪CLEAR楽曲", ""),
			new CommonMessageTableRecord(264, "GenreChainCardTracks", "♪楽曲数", ""),
			new CommonMessageTableRecord(265, "TicketDiscardInfo", "※すでに5枚所持している場合は破棄されます。", ""),
			new CommonMessageTableRecord(266, "MusicPlayStatusAverage", "平均達成率", ""),
			new CommonMessageTableRecord(267, "MusicPlayStatusClear", "CLEARした曲数", ""),
			new CommonMessageTableRecord(268, "ExtraInfoReliefLEGEND", "譜面ボーイズに勝利して特別な楽曲をGET！", ""),
			new CommonMessageTableRecord(269, "TicketMiniPaid03", "ちほー進行4倍", ""),
			new CommonMessageTableRecord(270, "TicketMiniPaid04", "ちほー進行5倍", ""),
			new CommonMessageTableRecord(271, "TicketMiniPaid05", "ちほー進行6倍", ""),
			new CommonMessageTableRecord(272, "TicketBigPaid03", "ちほー進行4倍チケット", ""),
			new CommonMessageTableRecord(273, "TicketBigPaid04", "ちほー進行5倍チケット", "4"),
			new CommonMessageTableRecord(274, "TicketBigPaid05", "ちほー進行6倍チケット", ""),
			new CommonMessageTableRecord(275, "LoginBonusPreviewInfo", "スタンプを集めるとこの報酬がもらえるよ!", ""),
			new CommonMessageTableRecord(276, "FriendBattleFirstInfoDendou", "勝利して伝導楽曲をGET！", ""),
			new CommonMessageTableRecord(277, "TicketBigInfo01", "ちほー進行距離", ""),
			new CommonMessageTableRecord(278, "TicketBigInfo02", "つあーメンバーレベルアップ", ""),
			new CommonMessageTableRecord(279, "TicketBigInfo03", "MASTER・Re:MASTER プレイ可能", ""),
			new CommonMessageTableRecord(280, "UtageUnlockedInfo", "トンデモ譜面が勢ぞろい！\nみんなで盛り上がっちゃおう！\n※でらっくすRATINGや\nトータルスコアに影響しません。", ""),
			new CommonMessageTableRecord(281, "UtageLockedInfo", "でらっくすRATING\n10000以上で解放！\n2人で合わせて10000でもOK！", ""),
			new CommonMessageTableRecord(282, "TrialNGbyUtage", "宴会場のため\nお誘いプレイはできません", ""),
			new CommonMessageTableRecord(283, "MusicSelectConnectNG_Utage", "宴会場のため店内マッチングはできません。", ""),
			new CommonMessageTableRecord(284, "Scroll_Level_Select_Utage", "遊び方をよく読んでからはじめてね！\u3000楽曲を変えたい時は、もどるボタンを押してね", ""),
			new CommonMessageTableRecord(285, "UtageOptionTitle", "固定オプション", ""),
			new CommonMessageTableRecord(286, "ExtraInfoLEGEND", "LEGEND到達で伝導楽曲をゲット！", ""),
			new CommonMessageTableRecord(287, "TicketBigShopWeekly", "ウィークリーちほー進行{0}倍チケット", ""),
			new CommonMessageTableRecord(288, "TicketBigShopWeeklyInfo", "移動距離に倍率がかかるチケットです", ""),
			new CommonMessageTableRecord(289, "TicketBigShopWeeklyConditions", "最大1枚まで所持できます。", ""),
			new CommonMessageTableRecord(290, "TicketBigShopChara", "つあメンレベルアップ{0}倍チケット", ""),
			new CommonMessageTableRecord(291, "TicketBigShopCharaInfo", "キャラクターレベルに倍率がかかるチケットです", ""),
			new CommonMessageTableRecord(292, "TicketBigShopCharaConditions", "最大5枚まで所持できます。", ""),
			new CommonMessageTableRecord(293, "ShopNotEnoughMaiMaile", "maiマイルが足りません", ""),
			new CommonMessageTableRecord(294, "ShopZeroItemStock", "在庫がありません", ""),
			new CommonMessageTableRecord(295, "ShopUserMaxStock", "所持数が上限に達しています", ""),
			new CommonMessageTableRecord(296, "ConfirmationOfGiftGiving", "に\nプレゼントを{0}個あげますか？", ""),
			new CommonMessageTableRecord(297, "Scroll_Collection_Shop", "交換したいアイテムを選択してね！", ""),
			new CommonMessageTableRecord(298, "CollectionWindowTextCollection", "新しいコレクションを獲得しました！", ""),
			new CommonMessageTableRecord(299, "CollectionWindowTextStamp", "スタンプを集めるとこの報酬がもらえるよ！", ""),
			new CommonMessageTableRecord(300, "CollectionWindowTextItem", "新しいアイテムを獲得しました！", ""),
			new CommonMessageTableRecord(301, "PartnerPresent", "プレゼント", ""),
			new CommonMessageTableRecord(302, "MusicSelectConnectNG_Kaleidx", "カレイドスコープのため\n店内マッチングはできません。", ""),
			new CommonMessageTableRecord(303, "CollectionPreview_Title", "選択したコレクションを設定しますか？", ""),
			new CommonMessageTableRecord(304, "CollectionPreview_Fukidashi", "プレビューは\n上画面でチェック！", ""),
			new CommonMessageTableRecord(305, "TicketBigInfo04", "フェスタポイント", "")
		};

		public static bool IsActive(this CommonMessageID self)
		{
			if (self >= CommonMessageID.Reset && self < CommonMessageID.End)
			{
				return self != CommonMessageID.Reset;
			}
			return false;
		}

		public static bool IsValid(this CommonMessageID self)
		{
			if (self >= CommonMessageID.Reset)
			{
				return self < CommonMessageID.End;
			}
			return false;
		}

		public static void Clamp(this CommonMessageID self)
		{
			if (self < CommonMessageID.Reset)
			{
				self = CommonMessageID.Reset;
			}
			else if ((int)self >= GetEnd())
			{
				self = (CommonMessageID)GetEnd();
			}
		}

		public static int GetEnd(this CommonMessageID self)
		{
			return GetEnd();
		}

		public static CommonMessageID FindID(string enumName)
		{
			for (CommonMessageID commonMessageID = CommonMessageID.Reset; commonMessageID < CommonMessageID.End; commonMessageID++)
			{
				if (commonMessageID.GetEnumName() == enumName)
				{
					return commonMessageID;
				}
			}
			return CommonMessageID.Invalid;
		}

		public static int GetEnd()
		{
			return records.Length;
		}

		public static int GetEnumValue(this CommonMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumValue;
			}
			return 0;
		}

		public static string GetEnumName(this CommonMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].EnumName;
			}
			return "";
		}

		public static string GetName(this CommonMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].Name;
			}
			return "";
		}

		public static string GetNameEx(this CommonMessageID self)
		{
			if (self.IsValid())
			{
				return records[(int)self].NameEx;
			}
			return "";
		}
	}
}
