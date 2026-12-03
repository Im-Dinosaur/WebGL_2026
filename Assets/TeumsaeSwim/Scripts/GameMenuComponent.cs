using UnityEngine;
using UnityEngine.UI;

namespace TeumsaeSwim
{
    public sealed class GameMenuComponent : MonoBehaviour
    {
        private SwimGame game; //게임 단계와 기록 진입점
        private Player player; //진주 소지 결과 조회
        private GameUIStyleComponent style; //공통 화면 디자인
        private GameObject homePanel; //시작 화면
        private GameObject pausePanel; //멈춤 화면
        private GameObject resultPanel; //결과 화면
        private GameObject helpPanel; //도움말 화면
        private GameObject rulesPage; //이동과 목표 안내
        private GameObject predatorsPage; //종류별 포식자 안내
        private Text recordLabel; //난이도별 기록
        private Text goalLabel; //난이도별 시간 목표
        private Text soundLabel; //음소거 안내
        private Text resultTitle; //성공 또는 실패 제목
        private Text resultTime; //결과 시간
        private Text resultHint; //결과 안내
        private Text resultCargo; //진주 운반 결과
        private Text resultTimeGoal; //시간 별 결과 사유
        private Text resultEscape; //탈출 별 결과 사유
        private Text resultCount; //획득한 별 개수
        private Text onlineStatus; //서버 저장 상태
        private Button doubleButton, coinDoubleButton;
        private Text modeLabel, coinPrice, passPrice;
        private bool purchasePending;
        private float selectAllowedAfter;
        private int pendingCoins;
        private bool pendingWasCoin;
        private const string CoinSku = "coin_100", NoAdsSku = "no_ads";
        private string sku(bool coin) => coin ? CoinSku : NoAdsSku;
        private GameObject shopPanel;
        private Text shopStatus;
        private Text shopInventory;
        private GameUIIconComponent baitShopCheck;
        private GameUIIconComponent shieldShopCheck;
        private Button baitProduct;
        private Button shieldProduct;
        private Button shopConfirm;
        private bool? selectedProduct;
        private GameUIIconComponent homeSound; //홈 소리 버튼 그림
        private readonly Button[] difficulties = new Button[3]; //선택 가능한 난이도
        private readonly GameUIIconComponent[] stars = new GameUIIconComponent[3]; //결과 별 그림
        private readonly GameUIIconComponent[] checks = new GameUIIconComponent[3]; //난이도 선택 표식
        private SwimDifficulty selected = SwimDifficulty.Practice; //처음 실행은 연습
        public string cargoResult => resultCargo.text; //실제 운반 결과 문구

        public void initialize(SwimGame owner, Player target, GameUIStyleComponent theme) //메뉴별 버튼과 게임 진입점 연결
        {
            game = owner;
            player = target;
            style = theme;
            createHome();
            createPause();
            createResult();
            createHelp();
            createShop();
            DummyIAP.OnChanged += onWalletChanged;
            selectDifficulty(selected);
            if (ScoreSaver.Instance != null) ScoreSaver.Instance.StatusChanged += showOnlineStatus;
        }

        private void OnDestroy()
        {
            DummyIAP.OnChanged -= onWalletChanged;
            if (ScoreSaver.Instance != null) ScoreSaver.Instance.StatusChanged -= showOnlineStatus;
        }

        private void showOnlineStatus(string value)
        {
            if (onlineStatus != null) onlineStatus.text = value;
        }

        // Home-only colors; shared pause, help, result and shop styling stay untouched.
        private static readonly Color homeCard = new Color32(8, 34, 57, 234);
        private static readonly Color homeLine = new Color32(69, 128, 164, 156);
        private static readonly Color homeButtonFace = new Color32(15, 39, 61, 255);
        private static readonly Color homeButtonBorder = new Color32(188, 224, 218, 255);
        private static readonly Color homeSelected = new Color32(127, 239, 185, 255);
        private static readonly Color homeInk = new Color32(9, 43, 44, 255);

        private void createHome() //기존 바닷속 아트와 로고를 유지하고 시작 동작을 한 영역으로 묶음
        {
            RectTransform outer = style.screen("Home", true);
            homePanel = outer.gameObject;
            RectTransform root = style.sheet(outer, "Home content"); //480×854 안전 영역에 재배치
            style.logo(root, new Vector2(0, 320), new Vector2(405, 128));
            // Keep the exact existing backdrop in view; identity sits below the logo.
            Button sound = homeAction(root, "", new Vector2(195, 395), new Vector2(46, 46), () => game.toggleMute(), 16);
            homeSound = style.icon(sound.GetComponent<RectTransform>(), SwimUIIcon.Sound, new Vector2(0, 1), 24, GameUIStyleComponent.cream);
            if (!string.IsNullOrEmpty(AuthManager.Uid))
            {
                RectTransform profile = style.card(root, "Guest profile", new Vector2(0, 232), new Vector2(302, 45),
                    homeCard, homeLine).rectTransform;
                style.picture(profile, "Profile head", "circle", new Vector2(-122, 6), Vector2.one * 10, GameUIStyleComponent.cream);
                style.picture(profile, "Profile silhouette", "round", new Vector2(-122, -6), new Vector2(17, 10), GameUIStyleComponent.cream);
                Text name = style.text(profile, AuthManager.GuestName, new Vector2(-47, 0), new Vector2(128, 30), 17,
                    GameUIStyleComponent.cream, TextAnchor.MiddleLeft, true);
                name.resizeTextForBestFit = true;
                name.resizeTextMinSize = 12;
                name.resizeTextMaxSize = 17;
                style.picture(profile, "Profile separator", "box", new Vector2(38, 0), new Vector2(1, 23), homeLine);
                homeAction(profile, "로그아웃", new Vector2(93, 0), new Vector2(86, 31), AuthManager.Logout, 15);
            }
            else
            {
                style.text(root, "숨고, 헤엄쳐 탈출해요", new Vector2(0, 232), new Vector2(394, 35), 23,
                    GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            }

            RectTransform board = style.card(root, "Dive actions", new Vector2(0, -187), new Vector2(438, 376),
                homeCard, homeLine).rectTransform;
            style.text(board, "난이도", new Vector2(-124, 159), new Vector2(146, 30), 21,
                GameUIStyleComponent.cream, TextAnchor.MiddleLeft, true);
            style.card(board, "Difficulty rail", new Vector2(0, 117), new Vector2(404, 54),
                homeButtonFace, new Color32(126, 166, 190, 224));
            for (int i = 0; i < difficulties.Length; i++)
            {
                SwimDifficulty value = (SwimDifficulty)i;
                Button choice = style.button(board, GameUIComponent.difficultyName(value),
                    new Vector2((i - 1) * 133, 117), new Vector2(132, 50), () => selectDifficulty(value), false, 22);
                choice.GetComponent<Image>().color = new Color32(126, 166, 190, 232);
                choice.transform.Find("Face").GetComponent<Image>().color = homeButtonFace;
                difficulties[i] = choice;
                checks[i] = style.icon(choice.targetGraphic.rectTransform, SwimUIIcon.Check, new Vector2(-41, 0), 15, homeInk);
            }
            goalLabel = style.text(board, "", new Vector2(0, 77), new Vector2(399, 20), 14, GameUIStyleComponent.cream);
            recordLabel = style.text(board, "", new Vector2(0, 56), new Vector2(400, 20), 13, GameUIStyleComponent.muted);

            Button start = style.button(board, "게임 시작", new Vector2(0, 4), new Vector2(402, 73), () => game.begin(selected), true, 30);
            start.GetComponent<Image>().color = new Color32(255, 220, 125, 255);
            start.transform.Find("Face").GetComponent<Image>().color = new Color32(187, 106, 24, 255);
            start.targetGraphic.color = new Color32(255, 183, 62, 255);
            start.GetComponentInChildren<Text>().color = new Color32(55, 26, 8, 255);
            Image shine = style.picture(start.targetGraphic.rectTransform, "Amber highlight", "pill", new Vector2(0, 26), new Vector2(336, 3),
                new Color32(255, 226, 134, 212));
            shine.transform.SetAsFirstSibling();
            style.icon(start.targetGraphic.rectTransform, SwimUIIcon.Chevron, new Vector2(166, 0), 25, new Color32(55, 26, 8, 255));

            homeAction(board, "상점", new Vector2(-102, -62), new Vector2(194, 53), openShop, 21);
            homeAction(board, "플레이 방법", new Vector2(102, -62), new Vector2(194, 53), openHelp, 21);

            string[] goals = { "탈출", "시간", "진주" };
            for (int i = 0; i < goals.Length; i++)
            {
                float x = (i - 1) * 117;
                style.icon(board, SwimUIIcon.Star, new Vector2(x, -122), 32, new Color32(208, 231, 206, 255));
                style.text(board, goals[i], new Vector2(x, -151), new Vector2(90, 27), 18,
                    GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            }
        }

        private Button homeAction(RectTransform parent, string caption, Vector2 position, Vector2 size,
            System.Action action, int fontSize)
        {
            Button button = style.button(parent, caption, position, size, action, false, fontSize);
            button.GetComponent<Image>().color = homeButtonBorder;
            button.transform.Find("Face").GetComponent<Image>().color = homeLine;
            button.targetGraphic.color = homeButtonFace;
            return button;
        }

        private RectTransform modal(string name, string title) //공통 메뉴 배경과 제목
        {
            RectTransform outer = style.screen(name, true); //뒤 입력을 막는 메뉴
            RectTransform tint = style.picture(outer, "Shade", "box", Vector2.zero, Vector2.zero, new Color(0, .05f, .09f, .5f)).rectTransform; //문구 대비용 막
            style.stretch(tint);
            RectTransform root = style.sheet(outer, name + " content"); //메뉴 배치
            style.logo(root, new Vector2(0, 343), new Vector2(215, 72));
            if (!string.IsNullOrEmpty(title)) style.text(root, title, new Vector2(0, 260), new Vector2(420, 62), 34, GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            return root;
        }

        private void createPause() //같은 분위기의 정지 메뉴
        {
            RectTransform root = modal("Pause", "잠깐, 숨 고르기"); //멈춤 배치
            pausePanel = root.parent.gameObject;
            style.illustration(root, "Resting fish", style.fish, new Vector2(0, 133), new Vector2(185, 130));
            style.text(root, "시간도 포식자도 잠시 쉬는 중이에요", new Vector2(0, 42), new Vector2(420, 32), 16, GameUIStyleComponent.muted);
            style.button(root, "계속 헤엄치기", new Vector2(0, -38), new Vector2(366, 65), () => game.resume(), true, 23);
            Button sound = style.button(root, "", new Vector2(0, -120), new Vector2(366, 51), () => game.toggleMute()); //소리 상태 전환
            soundLabel = sound.GetComponentInChildren<Text>();
            style.button(root, "시작 화면으로", new Vector2(0, -192), new Vector2(366, 51), () => game.home(), false, 18);
            style.text(root, "다른 창으로 이동하면 자동으로 멈춰요", new Vector2(0, -280), new Vector2(420, 31), 13, GameUIStyleComponent.muted);
        }

        private void createResult() //별 획득 사유와 재도전 동작
        {
            RectTransform root = modal("Result", ""); //결과 배치
            resultPanel = root.parent.gameObject;
            resultTitle = style.text(root, "", new Vector2(0, 260), new Vector2(430, 62), 34, GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            for (int i = 0; i < 3; i++) stars[i] = style.icon(root, SwimUIIcon.Star, new Vector2((i - 1) * 89, 174 + (i == 1 ? 9 : 0)), i == 1 ? 76 : 64, SwimArt.yellow);
            resultCount = style.text(root, "", new Vector2(0, 112), new Vector2(420, 31), 16, SwimArt.mint);
            resultTime = style.text(root, "", new Vector2(0, 60), new Vector2(420, 62), 39, GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            resultHint = style.text(root, "", new Vector2(0, 13), new Vector2(420, 30), 13, GameUIStyleComponent.muted);
            onlineStatus = style.text(root, "", new Vector2(0, -157), new Vector2(420, 20), 11, GameUIStyleComponent.muted);
            RectTransform summary = style.card(root, "Star results", new Vector2(0, -84), new Vector2(390, 133), GameUIStyleComponent.panel, GameUIStyleComponent.border).rectTransform; //개별 달성 조건
            resultEscape = style.text(summary, "", new Vector2(0, 39), new Vector2(350, 32), 16, GameUIStyleComponent.cream, TextAnchor.MiddleLeft);
            resultTimeGoal = style.text(summary, "", Vector2.zero, new Vector2(350, 32), 16, GameUIStyleComponent.cream, TextAnchor.MiddleLeft);
            resultCargo = style.text(summary, "", new Vector2(0, -39), new Vector2(350, 32), 16, GameUIStyleComponent.cream, TextAnchor.MiddleLeft);
            doubleButton = style.button(root, "광고 보고 점수 2배", new Vector2(-96, -193), new Vector2(183, 42), () => game.watchAdForDouble(), false, 14);
            coinDoubleButton = style.button(root, "30코인 · 점수 2배", new Vector2(96, -193), new Vector2(183, 42), () => game.spendCoinsForDouble(), false, 14);
            style.button(root, "같은 미로 다시 도전", new Vector2(0, -250), new Vector2(378, 49), () => game.restartWithAd(false), true, 20);
            style.button(root, "새 미로 헤엄치기", new Vector2(0, -310), new Vector2(378, 45), () => game.restartWithAd(true), false, 18);
            style.button(root, "시작 화면으로", new Vector2(0, -366), new Vector2(280, 40), () => game.home(), false, 16);
        }

        private void createHelp() //짧은 두 페이지로 나눈 규칙과 포식자 안내
        {
            RectTransform root = modal("Help", "헤엄 안내"); //도움말 배치
            helpPanel = root.parent.gameObject;
            style.button(root, "조작과 목표", new Vector2(-103, 199), new Vector2(194, 42), () => showHelpPage(false), false, 17);
            style.button(root, "포식자 도감", new Vector2(103, 199), new Vector2(194, 42), () => showHelpPage(true), false, 17);
            RectTransform rules = style.rect(root, "Rules page", Vector2.zero, Vector2.zero); //규칙 페이지
            RectTransform predators = style.rect(root, "Predators page", Vector2.zero, Vector2.zero); //도감 페이지
            rulesPage = rules.gameObject;
            predatorsPage = predators.gameObject;
            string[] titles = { "01   출구까지 헤엄쳐요", "02   이동하면서 꾹 눌러요", "03   숨고, 미끼로 유인해요", "04   별 세 개에 도전해요" }; //규칙 제목
            string[] bodies = {
                "스틱으로 움직여 빛나는 출구를 찾아요.\n시작·도착의 민트색 구역에서는 안전해요.",
                "좁은 틈에서는 꾹 누른 채 이동해요.\n그물도 움직이며 꾹 2초! 진행도는 유지돼요.",
                "풀숲에 완전히 숨으면 닿아도 잡히지 않아요.\n미끼는 드래그해 발사하고 주워 보충해요.",
                "탈출 + 시간 내 도착 + 진주 운반 = 별 3개!\n시간이 지나도 계속할 수 있어요. 잡히면 별 0개."
            }; //조작과 점수 규칙
            for (int i = 0; i < 4; i++)
            {
                RectTransform card = style.card(rules, "Rule " + (i + 1), new Vector2(0, 119 - i * 105), new Vector2(420, 94), GameUIStyleComponent.panel, GameUIStyleComponent.border).rectTransform; //규칙 카드
                style.text(card, titles[i], new Vector2(0, 24), new Vector2(380, 31), 18, SwimArt.yellow, TextAnchor.MiddleLeft, true);
                style.text(card, bodies[i], new Vector2(0, -17), new Vector2(380, 52), 14, GameUIStyleComponent.cream, TextAnchor.MiddleLeft);
            }
            for (int i = 0; i < game.predatorTypes.Count; i++)
            {
                PredatorTypeProfile profile = game.predatorTypes[i]; //실제 종류 설정
                RectTransform card = style.card(predators, "Predator " + profile.title, new Vector2(0, 119 - i * 105), new Vector2(420, 94), GameUIStyleComponent.panel, GameUIStyleComponent.border).rectTransform; //도감 카드
                style.illustration(card, profile.title, profile.sprite, new Vector2(-153, 0), new Vector2(94, 77));
                style.text(card, profile.title, new Vector2(46, 21), new Vector2(270, 30), 19, profile.color, TextAnchor.MiddleLeft, true);
                style.text(card, profile.hint, new Vector2(46, -16), new Vector2(270, 49), 14, GameUIStyleComponent.cream, TextAnchor.MiddleLeft);
            }
            style.text(root, "PC  WASD 이동 · SPACE 꾹 · 마우스 드래그 조준\nE 빠른 발사 · ESC 멈춤 · 미끼 최대 4개 / 보급 30초", new Vector2(0, -275), new Vector2(442, 44), 12, GameUIStyleComponent.muted);
            style.text(root, "BGM: Underwater Ambient Pad · isaiah658 · CC0", new Vector2(0, -309), new Vector2(442, 20), 10, GameUIStyleComponent.muted);
            style.button(root, "알겠어, 헤엄칠 준비 됐어", new Vector2(0, -350), new Vector2(390, 57), () => helpPanel.SetActive(false), true, 20);
            showHelpPage(false);
            helpPanel.SetActive(false);
        }

        private static readonly Color shopNavy = new Color32(5, 30, 49, 246);
        private static readonly Color shopStroke = new Color32(179, 213, 225, 255);
        private static readonly Color shopMint = new Color32(125, 247, 198, 255);

        private void createShop()
        {
            // Preserve the existing shop ocean art rather than using the reference image as UI.
            RectTransform outer = style.screen("Dummy shop", true);
            shopPanel = outer.gameObject;
            RectTransform root = style.sheet(outer, "Dummy shop content");
            Button back = homeAction(root, "뒤로", new Vector2(-167, 375), new Vector2(115, 43), closeShop, 20);
            var arrow = style.icon(back.targetGraphic.rectTransform, SwimUIIcon.Chevron, new Vector2(-36, 0), 16, GameUIStyleComponent.cream);
            arrow.rectTransform.localScale = new Vector3(-1, 1, 1);
            back.GetComponentInChildren<Text>().rectTransform.anchoredPosition = new Vector2(12, 0);
            Text title = style.text(root, "바닷속 보급 상점", new Vector2(0, 300), new Vector2(434, 80), 45,
                GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            Outline titleLine = title.gameObject.AddComponent<Outline>();
            titleLine.effectColor = new Color32(4, 23, 41, 255);
            titleLine.effectDistance = new Vector2(3, -3);
            RectTransform demo = style.card(root, "Mock purchase notice", new Vector2(0, 223), new Vector2(226, 38),
                homeSelected, shopMint).rectTransform;
            style.text(demo, "수업용 모의 결제", Vector2.zero, new Vector2(210, 35), 20, homeInk, TextAnchor.MiddleCenter, true);
            style.text(root, "실제 결제되지 않아요", new Vector2(0, 188), new Vector2(406, 29), 17,
                GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);

            var coins = DummyIAP.GetProduct(CoinSku);
            var pass = DummyIAP.GetProduct(NoAdsSku);
            baitProduct = makeShopProduct(root, true, new Vector2(0, 86), coins.title, "100", coins.price,
                "탈출 결과에서 30코인으로\n한 판의 점수를 2배로", out baitShopCheck);
            shieldProduct = makeShopProduct(root, false, new Vector2(0, -56), pass.title, "1회", pass.price,
                "전면 광고만 제거\n보상형 광고는 그대로", out shieldShopCheck);
            homeAction(root, "테스트 모드", new Vector2(125, -323), new Vector2(200, 43), cycleMode, 15);
            modeLabel = style.text(root, "", new Vector2(133, 375), new Vector2(187, 35), 15, GameUIStyleComponent.cream);
            RectTransform stock = style.card(root, "Inventory", new Vector2(0, -161), new Vector2(417, 42),
                shopNavy, shopStroke).rectTransform;
            style.text(stock, "보유 수량", new Vector2(-136, 0), new Vector2(113, 33), 18,
                GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            style.picture(stock, "Stock separator", "box", new Vector2(-70, 0), new Vector2(1, 23), shopStroke);
            shopInventory = style.text(stock, "", new Vector2(65, 0), new Vector2(253, 36), 17,
                GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            RectTransform statusBack = style.card(root, "Checkout result", new Vector2(0, -199), new Vector2(417, 29), shopNavy, shopStroke).rectTransform;
            shopStatus = style.text(statusBack, "", Vector2.zero, new Vector2(407, 26), 14, shopMint,
                TextAnchor.MiddleCenter, true);
            shopConfirm = style.button(root, "모의 결제 확정", new Vector2(0, -252), new Vector2(405, 68), confirmShopItem, true, 29);
            shopConfirm.GetComponent<Image>().color = new Color32(255, 220, 125, 255);
            shopConfirm.transform.Find("Face").GetComponent<Image>().color = new Color32(187, 106, 24, 255);
            shopConfirm.targetGraphic.color = new Color32(255, 183, 62, 255);
            shopConfirm.GetComponentInChildren<Text>().color = new Color32(55, 26, 8, 255);
            homeAction(root, "취소", new Vector2(-105, -323), new Vector2(165, 43), closeShop, 18);
            shopPanel.SetActive(false);
        }

        private Button makeShopProduct(RectTransform root, bool bait, Vector2 pos, string label, string count,
            string price, string benefit, out GameUIIconComponent selectedMark)
        {
            Button button = style.button(root, "", pos, new Vector2(433, 130), () => selectShopItem(bait));
            button.gameObject.name = "Button " + label;
            button.GetComponent<Image>().color = shopStroke;
            button.transform.Find("Face").GetComponent<Image>().color = shopNavy;
            button.targetGraphic.color = shopNavy;
            var disabled = button.colors;
            disabled.disabledColor = new Color32(163, 182, 186, 255);
            button.colors = disabled;
            RectTransform face = button.targetGraphic.rectTransform;
            style.picture(face, "Item bubble", "circle", new Vector2(-150, 0), new Vector2(77, 77),
                bait ? new Color32(56, 51, 63, 255) : new Color32(21, 94, 125, 255));
            style.picture(face, "Item ring", "ring", new Vector2(-150, 0), new Vector2(77, 77),
                bait ? new Color32(241, 154, 93, 255) : new Color32(147, 232, 243, 255));
            if (bait)
                style.icon(face, SwimUIIcon.Bait, new Vector2(-150, 0), 48, new Color32(255, 190, 113, 255));
            else
            {
                RectTransform badge = style.picture(face, "Shield crest", "round", new Vector2(-150, 5), new Vector2(37, 34), shopMint).rectTransform;
                style.picture(badge, "Shield center", "round", Vector2.zero, new Vector2(29, 25), new Color32(57, 207, 219, 255));
                var tip = style.picture(face, "Shield tip", "triangle", new Vector2(-150, -14), new Vector2(34, 19), shopMint).rectTransform;
                tip.localEulerAngles = new Vector3(0, 0, -90);
            }
            style.picture(face, "Item separator", "box", new Vector2(-101, 0), new Vector2(1, 91), homeLine);
            style.picture(face, "Price separator", "box", new Vector2(82, 0), new Vector2(1, 91), homeLine);
            style.text(face, label, new Vector2(-20, 34), new Vector2(145, 37), 24, GameUIStyleComponent.cream, TextAnchor.MiddleLeft, true);
            selectedMark = style.icon(face, SwimUIIcon.Check, new Vector2(68, 34), 20, shopMint);
            RectTransform countBadge = style.card(face, "Quantity", new Vector2(-61, 0), new Vector2(60, 27), shopNavy, shopStroke).rectTransform;
            style.text(countBadge, count, Vector2.zero, new Vector2(56, 26), 17, GameUIStyleComponent.cream, TextAnchor.MiddleCenter, true);
            style.text(face, benefit, new Vector2(-8, -33), new Vector2(169, 44), 13, GameUIStyleComponent.cream, TextAnchor.MiddleLeft);
            RectTransform priceBadge = style.card(face, "Mock price", new Vector2(146, 1), new Vector2(108, 39),
                new Color32(255, 188, 67, 255), new Color32(255, 221, 113, 255)).rectTransform;
            Text priceLabel = style.text(priceBadge, price, Vector2.zero, new Vector2(100, 36), 17, new Color32(55, 26, 8, 255),
                TextAnchor.MiddleCenter, true);
            if (bait) coinPrice = priceLabel; else passPrice = priceLabel;
            return button;
        }

        private void closeShop()
        {
            selectedProduct = null;
            shopPanel.SetActive(false);
        }

        private DummyIAP iap => FindAnyObjectByType<DummyIAP>();
        private void cycleMode()
        {
            if (iap == null || DummyIAP.IsBusy) return;
            iap.testMode = (TestMode)(((int)iap.testMode + 1) % 3);
            refreshShop("테스트 모드를 바꿨어요.");
        }

        private void openShop()
        {
            selectedProduct = null;
            shopPanel.SetActive(true);
            if (!DummyIAP.IsReady && !DummyIAP.IsBusy && !string.IsNullOrEmpty(AuthManager.Uid))
                DummyIAP.Init(AuthManager.Uid, AuthManager.IdToken, onWalletChanged);
            refreshShop(DummyIAP.IsReady ? "상품을 선택하세요." : "코인 정보를 불러오는 중 · 안 되면 다시 열어 주세요.");
        }

        private void selectShopItem(bool coin)
        {
            if (Time.realtimeSinceStartup < selectAllowedAfter || !DummyIAP.IsReady || DummyIAP.IsBusy) return;
            selectedProduct = coin;
            var info = DummyIAP.GetProduct(sku(coin));
            refreshShop(info.title + " · 모의 " + info.price);
        }

        private void confirmShopItem()
        {
            if (!selectedProduct.HasValue || DummyIAP.IsBusy) return;
            bool coin = selectedProduct.Value;
            pendingCoins = DummyIAP.Coins;
            pendingWasCoin = coin;
            selectedProduct = null;
            DummyIAP.Buy(sku(coin), result => {
                // Block the pointer-up from selecting a product behind the closing checkout.
                selectAllowedAfter = Time.realtimeSinceStartup + 0.35f;
                purchasePending = result.state == PurchaseState.Pending && DummyIAP.IsBusy;
                string msg;
                switch (result.state)
                {
                    case PurchaseState.Success: msg = "구매 완료"; break;
                    case PurchaseState.Cancelled: msg = "구매 취소 · 지급 없음"; break;
                    case PurchaseState.Pending: msg = purchasePending ? "결제 대기 중 · 완료되면 자동 갱신" : settlementMessage(); break;
                    case PurchaseState.AlreadyOwned: msg = "이미 보유한 상품이에요."; break;
                    default: msg = "구매 실패 · " + result.message; break;
                }
                refreshShop(msg);
            });
        }

        private string settlementMessage() => (pendingWasCoin ? DummyIAP.Coins > pendingCoins : DummyIAP.IsOwned(NoAdsSku))
            ? "대기 결제 완료 · 보유 내역 갱신" : "대기 결제 실패 · 지급 없음";

        private void onWalletChanged()
        {
            if (shopPanel.activeSelf)
            {
                if (purchasePending && !DummyIAP.IsBusy)
                {
                    purchasePending = false;
                    refreshShop(settlementMessage());
                }
                else refreshShop(DummyIAP.IsReady && shopStatus.text.StartsWith("코인 정보") ? "상품을 선택하세요." : shopStatus.text);
            }
            if (resultPanel.activeSelf) coinDoubleButton.gameObject.SetActive(game.canCoinDouble);
        }

        private void refreshShop(string message)
        {
            bool ready = DummyIAP.IsReady && !DummyIAP.IsBusy;
            bool owned = DummyIAP.IsOwned(NoAdsSku);
            baitProduct.interactable = ready;
            shieldProduct.interactable = ready && !owned;
            shopConfirm.interactable = ready && selectedProduct.HasValue && (selectedProduct == true || !owned);
            bool choosingCoin = selectedProduct == true, choosingPass = selectedProduct == false;
            baitProduct.GetComponent<Image>().color = choosingCoin ? shopMint : shopStroke;
            shieldProduct.GetComponent<Image>().color = choosingPass ? shopMint : shopStroke;
            baitShopCheck.gameObject.SetActive(choosingCoin);
            shieldShopCheck.gameObject.SetActive(choosingPass);
            coinPrice.text = DummyIAP.GetProduct(CoinSku).price;
            passPrice.text = owned ? "보유 완료" : DummyIAP.GetProduct(NoAdsSku).price;
            shopInventory.text = DummyIAP.IsReady ? "코인 " + DummyIAP.Coins + (owned ? " · 광고 제거" : "") : "동기화 전";
            modeLabel.text = iap == null || iap.testMode == TestMode.Normal ? "테스트: 정상" :
                iap.testMode == TestMode.AlwaysFail ? "테스트: 실패" : "테스트: 대기";
            shopStatus.text = message;
        }

        public void openHelp() //규칙 페이지 열기
        {
            showHelpPage(false);
            helpPanel.SetActive(true);
        }

        public void showHelpPage(bool predators) //도움말 탭 전환
        {
            rulesPage.SetActive(!predators);
            predatorsPage.SetActive(predators);
        }

        public void showPhase() //진행 단계에 맞는 메뉴와 결과 갱신
        {
            homePanel.SetActive(game.phase == SwimPhase.Home);
            pausePanel.SetActive(game.phase == SwimPhase.Paused);
            bool ended = game.phase == SwimPhase.Won || game.phase == SwimPhase.Lost; //결과 확정 상태
            resultPanel.SetActive(ended);
            helpPanel.SetActive(false);
            shopPanel.SetActive(false);
            if (game.phase == SwimPhase.Home) selectDifficulty(selected);
            if (ended)
            {
                bool won = game.phase == SwimPhase.Won; //탈출 성공
                resultTitle.text = won ? "바깥바다에 도착!" : "앗, 들켜 버렸어";
                resultTitle.color = won ? SwimArt.mint : SwimArt.coral;
                resultCount.text = won ? "별 " + game.stars + "개 · 점수 " + game.resultScore + " · 최고 점수 " + PlayerPrefs.GetInt(ScoreSaver.LocalBestKey, 0) : "다시 숨고, 다시 헤엄쳐요";
                doubleButton.gameObject.SetActive(game.canDouble);
                coinDoubleButton.gameObject.SetActive(game.canCoinDouble);
                showOnlineStatus(ScoreSaver.Instance != null ? ScoreSaver.Instance.Status : "");
                bool[] earned = { won, game.timeStar, game.cargoDelivered }; //별별 확정 결과
                for (int i = 0; i < 3; i++) stars[i].configure(SwimUIIcon.Star, earned[i] ? SwimArt.yellow : GameUIStyleComponent.border, earned[i]);
                resultTime.text = GameUIComponent.formatTime(game.elapsed);
                resultHint.text = won ? game.newRecord ? "새로운 최고 기록!" : game.bestTime(game.difficulty) > 0 ? GameUIComponent.difficultyName(game.difficulty) + " · 최고 " + GameUIComponent.formatTime(game.bestTime(game.difficulty)) : "무사히 탈출했어요!" : "풀숲에 완전히 숨거나, 미끼로 유인해 봐요";
                resultEscape.text = won ? "탈출 성공 · 별 +1" : "탈출 실패 · 별은 도착해야 얻어요";
                resultEscape.color = won ? SwimArt.mint : GameUIStyleComponent.muted;
                resultTimeGoal.text = (game.timeStar ? "시간 목표 달성 · " : "시간 목표 미달성 · ") + GameUIComponent.clockTime(game.timeGoal) + " 이내";
                resultTimeGoal.color = game.timeStar ? SwimArt.mint : GameUIStyleComponent.muted;
                resultCargo.text = game.cargoDelivered ? "진주 운반 성공 · 1/1" : !won && player.hasCargo ? "진주 운반 실패" : "진주 미획득 · 0/1";
                resultCargo.color = game.cargoDelivered ? SwimArt.mint : GameUIStyleComponent.muted;
            }
            refreshSound();
        }

        public void refreshSound() //여러 화면의 소리 상태 동기화
        {
            homeSound.configure(game.muted ? SwimUIIcon.Muted : SwimUIIcon.Sound, GameUIStyleComponent.cream);
            soundLabel.text = game.muted ? "소리 켜기" : "소리 끄기";
        }

        private void selectDifficulty(SwimDifficulty value) //선택 상태와 기록 및 시간 목표 표시
        {
            selected = value;
            for (int i = 0; i < 3; i++)
            {
                bool active = i == (int)value; //선택한 버튼
                difficulties[i].targetGraphic.color = active ? homeSelected : homeButtonFace;
                Text caption = difficulties[i].GetComponentInChildren<Text>(); //선택 이름
                caption.color = active ? homeInk : GameUIStyleComponent.cream;
                caption.rectTransform.anchoredPosition = new Vector2(active ? 8 : 0, 0);
                checks[i].gameObject.SetActive(active);
            }
            float best = game.bestTime(value); //난이도별 최고 기록
            recordLabel.text = best > 0 ? "최고 기록 " + GameUIComponent.formatTime(best) : "첫 탈출 기록을 만들어 보세요";
            int count = game.predatorCountFor(value); //Inspector 설정과 동일한 포식자 수
            goalLabel.text = "포식자 " + count + "마리  ·  시간 별 " + GameUIComponent.clockTime(game.timeGoalFor(value)) + " 이내";
        }
    }
}
