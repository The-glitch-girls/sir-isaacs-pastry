using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Credits modal (Credits.tscn + credits.gd): team, roles, special thanks
    /// and external resources from credits.json in a scrolling column.
    /// </summary>
    public class Credits : MonoBehaviour
    {
        const int TeamNameSize = 42;
        const int SectionTitleSize = 26;
        const int SubtitleSize = 32;
        const int MemberNameSize = 30;
        const int MemberLinkSize = 24;
        const float VerticalSpacer = 16f;
        const float ColumnWidth = 560f;

        Dictionary<string, object> creditsData;
        Dictionary<string, object> generalData;
        RectTransform content;

        public static Credits Create(Transform parent)
        {
            var rt = UIFactory.Rect(parent, "Credits", 0f, 0f, 1152f, 648f);
            var credits = rt.gameObject.AddComponent<Credits>();
            credits.Build(rt);
            return credits;
        }

        void Build(RectTransform root)
        {
            var bg = UIFactory.Image(root, "Background", Assets.Background("credits_bg"), 0f, 0f, 1152f, 648f);
            bg.raycastTarget = true;

            // ScrollContainer → masked viewport with a vertical content column
            var scroll = UIFactory.Rect(root, "ScrollContainer", 298f, 97f, 572f, 444f);
            var hit = scroll.gameObject.AddComponent<Image>();
            hit.color = new Color(0f, 0f, 0f, 0f);
            scroll.gameObject.AddComponent<RectMask2D>();
            content = UIFactory.Rect(scroll, "VBoxContainer", 0f, 0f, ColumnWidth, 444f);
            Layout.VBox(content, new RectOffset(), 2f, TextAnchor.MiddleCenter);
            Layout.FitHeight(content).verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var scrollRect = scroll.gameObject.AddComponent<ScrollRect>();
            scrollRect.content = content;
            scrollRect.viewport = scroll;
            scrollRect.horizontal = false;
            scrollRect.movementType = ScrollRect.MovementType.Clamped;
            scrollRect.scrollSensitivity = 30f;

            var close = UIFactory.TextureButton(root, "close_button", Assets.Ui("back"), null, 270f, 521f, 49f, 50f);
            UIFactory.OnClick(close, OnCloseButtonPressed);

            LoadCreditsData();
            PopulateCredits();
        }

        void LoadCreditsData()
        {
            var data = DataLoader.ReadDict("credits");
            generalData = data.Dict("general");
            string lang = GlobalManager.I.gameLanguage;
            creditsData = data.ContainsKey(lang) ? data.Dict(lang) : data.Dict(GlobalManager.DefaultLanguage);
        }

        void PopulateCredits()
        {
            var labels = creditsData.Dict("labels");

            // --- Team name ---
            Centered(content, generalData.Str("team_name", "Team Name"), TeamNameSize);

            // --- Members ---
            var members = Box("MemberBox");
            var membersArr = generalData.List("members");
            if (membersArr.Count > 0)
            {
                SectionTitle(members, labels.Str("members"));
                for (int i = 0; i < membersArr.Count; i++)
                {
                    var member = membersArr[i].AsDict();
                    var memberBox = Column(members, "Member", i < membersArr.Count - 1 ? 4f : 0f);
                    Centered(memberBox, member.Str("name"), MemberNameSize);
                    foreach (var social in member.List("socials")) SocialLinkBox(memberBox, social.AsDict());
                    CreateSpacers(i, membersArr.Count, members);
                }
            }
            SectionSeparator(members);

            // --- Roles ---
            var roles = Box("RolesBox");
            var rolesArr = generalData.List("roles");
            if (rolesArr.Count > 0)
            {
                SectionTitle(roles, creditsData.Str("roles_section_title", "Roles"));
                var titles = creditsData.Dict("roles_titles");
                for (int i = 0; i < rolesArr.Count; i++)
                {
                    var role = rolesArr[i].AsDict();
                    Centered(roles, titles.Str(role.Str("key"), "Role"), SubtitleSize);
                    var people = new List<string>(16);
                    foreach (var person in role.List("people"))
                    {
                        string p = person as string ?? "";
                        people.Add(p == "all_team" ? labels.Str("all_team", "All team") : p);
                    }
                    if (people.Count > 0) Centered(roles, string.Join(", ", people), MemberNameSize);
                    CreateSpacers(i, rolesArr.Count, roles);
                }
            }
            SectionSeparator(roles);

            // --- Special thanks ---
            var thanks = Box("ThanksBox");
            var specialThanks = creditsData.Dict("special_thanks");
            if (specialThanks.Count > 0)
            {
                SectionTitle(thanks, labels.Str("special_thanks"));
                foreach (var pair in specialThanks)
                {
                    var section = pair.Value.AsDict();
                    var box = Column(thanks, pair.Key, 0f);
                    Centered(box, section.Str("text", pair.Key), MemberNameSize);
                    foreach (var author in section.List("authors"))
                    {
                        var social = new Dictionary<string, object>
                        {
                            { "type", "soundcloud" },
                            { "url", author.AsDict().Str("url") },
                        };
                        SocialLinkBox(box, social);
                    }
                }
            }
            SectionSeparator(thanks);

            // --- External resources ---
            var resources = creditsData.List("resources");
            if (resources.Count > 0)
            {
                SectionTitle(thanks, labels.Str("resources", "External Resources"));
                for (int i = 0; i < resources.Count; i++)
                {
                    string text = resources[i].AsDict().Str("text");
                    if (text != "") Centered(thanks, text, MemberLinkSize);
                    CreateSpacers(i, resources.Count, thanks);
                }
            }
        }

        // ---- Builders ----

        RectTransform Box(string name) => Column(content, name, 0f);

        static RectTransform Column(Transform parent, string name, float separation)
        {
            var rt = UIFactory.Rect(parent, name, 0f, 0f, ColumnWidth, 0f);
            Layout.VBox(rt, new RectOffset(), separation, TextAnchor.MiddleCenter);
            Layout.FitHeight(rt).verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            return rt;
        }

        static Text Centered(Transform parent, string text, int size)
        {
            var label = UIFactory.Label(parent, "Label", text, null, size, Color.white, 0f, 0f, ColumnWidth, 0f, TextAnchor.UpperCenter);
            var style = UITheme.CreditsLabel;
            style.size = size;
            style.Apply(label);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            Layout.Element(label, preferredWidth: ColumnWidth);
            return label;
        }

        static void SectionTitle(Transform parent, string text) => Centered(parent, text, SectionTitleSize);

        static void CreateSpacers(int i, int count, Transform box)
        {
            if (i < count - 1) Layout.Spacer(box, VerticalSpacer);
        }

        static void SectionSeparator(Transform parent)
        {
            var box = Column(parent, "Separator", 0f);
            Layout.Spacer(box, VerticalSpacer);
            Centered(box, "~ * ~", SubtitleSize);
            Layout.Spacer(box, VerticalSpacer);
        }

        /// <summary>Icon + username row that opens the profile URL.</summary>
        static void SocialLinkBox(Transform parent, Dictionary<string, object> social)
        {
            string url = social.Str("url");
            string trimmed = url.TrimEnd('/');
            int slash = trimmed.LastIndexOf('/');
            string username = slash >= 0 ? trimmed.Substring(slash + 1) : url;

            var row = UIFactory.Rect(parent, "Social", 0f, 0f, ColumnWidth, 0f);
            Layout.HBox(row, 4f, TextAnchor.MiddleCenter);
            Layout.FitHeight(row).verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var icon = UIFactory.TextureButton(row, "Icon", Assets.Sprite("Art/icons/" + social.Str("type")), null, 0f, 0f, 24f, 24f);
            var iconImage = icon.GetComponent<Image>();
            if (iconImage != null) iconImage.preserveAspect = true;
            Layout.Element(icon, minWidth: 24f, minHeight: 24f, preferredWidth: 24f, preferredHeight: 24f);
            UIFactory.OnClick(icon, () => Application.OpenURL(url));

            var label = UIFactory.Label(row, "User", username, null, 28, Color.white, 0f, 0f, 0f, 0f, TextAnchor.MiddleCenter);
            UITheme.CreditsLabel.Apply(label);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.raycastTarget = true;
            var link = label.gameObject.AddComponent<CreditsLink>();
            link.url = url;
            link.label = label;
            link.baseColor = label.color;
        }

        void OnCloseButtonPressed()
        {
            AudioManager.I.PlayClick();
            Destroy(gameObject);
        }
    }

    /// <summary>Clickable username that lightens on hover.</summary>
    public class CreditsLink : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public string url;
        public Text label;
        public Color baseColor;

        public void OnPointerEnter(PointerEventData e) => label.color = Color.Lerp(baseColor, Color.white, 0.2f);
        public void OnPointerExit(PointerEventData e) => label.color = baseColor;

        public void OnPointerClick(PointerEventData e)
        {
            if (e.button == PointerEventData.InputButton.Left) Application.OpenURL(url);
        }
    }
}
