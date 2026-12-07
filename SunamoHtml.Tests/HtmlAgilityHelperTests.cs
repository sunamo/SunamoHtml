
using SunamoHtml.Html;

namespace SunamoHtml.Tests;

public class HtmlAgilityHelperTests
{
    /// <summary>
    /// A document loaded from markup finds a nested node by its attribute.
    /// </summary>
    [Fact]
    public void CreateHtmlDocumentTest()
    {
        var htmlDocument = HtmlAgilityHelper.CreateHtmlDocument();
        htmlDocument.LoadHtml("<html><body><div><div class=\"css-j7qwjs\">detail</div></div></body></html>");
        var node = HtmlAgilityHelper.NodeWithAttr(htmlDocument.DocumentNode, true, "div", "class", "css-j7qwjs");

        Assert.Equal("detail", node.InnerText);
    }
    [Fact]
    public void PairsDdDtTest2()
    {
        var input = "<div class=\"css-j7qwjs\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-tm1g54\">Cena<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-urnwfg\">1​<!-- -->5​<!-- -->&nbsp;​<!-- -->5​<!-- -->0​<!-- -->0​<!-- -->&nbsp;​<!-- -->K​<!-- -->č​<!-- -->/​<!-- -->m​<!-- -->ě​<!-- -->s​<!-- -->í​<!-- -->c​</dd></div><hr class=\"MuiDivider-root MuiDivider-fullWidth css-1vr5n9i\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-tm1g54\">Poznámka k ceně<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-urnwfg\">+ záloha poplatky a energie 4.400 Kč. Vratná kauce 19.900 Kč. Odměna RK 14.900 Kč.</dd></div><hr class=\"MuiDivider-root MuiDivider-fullWidth css-1vr5n9i\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-tm1g54\">Příslušenství<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-urnwfg\"><div class=\"css-wkk1xk\"><div class=\"MuiBox-root css-1b7capf\">Bez výtahu</div><div class=\"MuiBox-root css-1b7capf\">Nemá bezbariérový přístup</div><div class=\"MuiBox-root css-1b7capf\">Zařízeno</div></div></dd></div><hr class=\"MuiDivider-root MuiDivider-fullWidth css-1vr5n9i\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-tm1g54\">Stavba<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-urnwfg\">Cihlová, V dobrém stavu, 3. podlaží</dd></div><hr class=\"MuiDivider-root MuiDivider-fullWidth css-1vr5n9i\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-tm1g54\">Infrastruktura<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-urnwfg\">Silnice, MHD, Autobus</dd></div><hr class=\"MuiDivider-root MuiDivider-fullWidth css-1vr5n9i\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-tm1g54\">Plocha<!-- -->:<button class=\"MuiButtonBase-root MuiIconButton-root MuiIconButton-sizeMedium css-19gpipq\" tabindex=\"0\" type=\"button\"><svg class=\"MuiSvgIcon-root MuiSvgIcon-fontSizeMedium css-1ew05aa\" focusable=\"false\" aria-hidden=\"true\" viewBox=\"0 0 24 24\" data-testid=\"InfoIcon\"><path data=\"M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2m1 15h-2v-6h2zm0-8h-2V7h2z\"></path></svg></button></dt><dd class=\"MuiTypography-root MuiTypography-body1 css-urnwfg\"><div class=\"MuiBox-root css-e2su9m\">Užitná plocha 65 m²</div><div class=\"MuiBox-root css-e2su9m\">Celková plocha 65 m²</div></dd></div><hr class=\"MuiDivider-root MuiDivider-fullWidth css-1vr5n9i\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-tm1g54\">Vlastnictví<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-urnwfg\">Osobní</dd></div><hr class=\"MuiDivider-root MuiDivider-fullWidth css-1vr5n9i\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-tm1g54\">Ostatní<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-urnwfg\"><div class=\"MuiBox-root css-jmbq56\"></div><div class=\"MuiBox-root css-e2su9m\">K nastěhování ihned</div></dd></div><hr class=\"MuiDivider-root MuiDivider-fullWidth css-1vr5n9i\"><div class=\" printStyles_noPrint__nu38M MuiBox-root css-0\"><div class=\"css-11wv1wc\"><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-f5eh9m\">Zobrazeno<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-1qhj9gc\">16&nbsp;876×</dd></div><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-f5eh9m\">Vloženo<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-1qhj9gc\">4. 11. 2024</dd></div><div class=\"css-1xhj18k\"><dt class=\"MuiTypography-root MuiTypography-body1 css-f5eh9m\">Upraveno<!-- -->:</dt><dd class=\"MuiTypography-root MuiTypography-body1 css-1qhj9gc\">14. 12. 2024</dd></div></div></div></div>";
        var htmlDocument = HtmlAgilityHelper.CreateHtmlDocument();
        htmlDocument.LoadHtml(input);
        Dictionary<string, string> replacements = new Dictionary<string, string>();
        var pairs = HtmlAgilityHelper.PairsDdDt(htmlDocument.DocumentNode, true, replacements);
        var accessories = pairs["Příslušenství:"];
        var area = pairs["Plocha:"];
    }
    [Fact]
    public void PairsDdDtTest()
    {
        var input = @"<div class=""b-definition-columns mb-0"">
			<dl>
	<dt>Číslo zakázky</dt>
	<dd>IDNES-01994</dd>
	<dt>Cena</dt>
	<dd>
		4 700 000 Kč
				<a href=""http://www.finmarket.cz/hypoteky/srovnani/?utm_source=reality.idnes&amp;utm_medium=text&amp;utm_campaign=hypoteka&amp;realty_value=4700000"" target=""_blank"" id=""kalkulacka-button-atribut"" rel=""nofollow"" class=""b-detail__mortgage font-sm no-print"" data-hypobrand=""Partners"">
			<span class=""icon icon--calculator color-blue"">
				<svg class=""icon__svg"" xmlns:xlink=""http://www.w3.org/1999/xlink"">
					<use xlink:href=""/ui/image/extend/icons/icons.svg#icon-calculator"" x=""0"" y=""0"" width=""100%"" height=""100%""></use>
				</svg>
			</span>
					Spočítat hypotéku
				</a>
	</dd>
					<dt>Konstrukce budovy</dt>
					<dd>cihlová</dd>
					<dt>Stav budovy</dt>
					<dd>dobrý stav</dd>
					<dt>Poloha domu</dt>
					<dd>samostatný</dd>
					<dt>Plocha pozemku</dt>
					<dd>281 m<sup>2</sup></dd>
					<dt>Užitná plocha</dt>
					<dd>63 m<sup>2</sup></dd>
					<dt>Plocha zahrady</dt>
					<dd>163 m<sup>2</sup></dd>
					<dt>Sklep</dt>
					<dd>
			<span class=""icon icon--check"">
				<svg class=""icon__svg"" xmlns:xlink=""http://www.w3.org/1999/xlink"">
					<use xlink:href=""/ui/image/extend/icons/icons.svg#icon-check"" x=""0"" y=""0"" width=""100%"" height=""100%""></use>
				</svg>
			</span>
		</dd>
					<dt>Parkování</dt>
					<dd>parkování na ulici</dd>
					<dt>Plyn</dt>
					<dd>zaveden</dd>
					<dt>Topení</dt>
					<dd>ústřední - elektrické</dd>
					<dt>Elektřina</dt>
					<dd>230V, zavedena</dd>
					<dt>Voda</dt>
					<dd>veřejný</dd>
					<dt>Odpad</dt>
					<dd>veřejná kanalizace</dd>
					<dt>Vybavení domu</dt>
					<dd>částečně zařízený</dd>
					<dt>PENB</dt>
						<dd>G</dd>
			</dl>
</div>";
        var htmlDocument = HtmlAgilityHelper.CreateHtmlDocument();
        htmlDocument.LoadHtml(input);
        Dictionary<string, string> replacements = new Dictionary<string, string>();
        replacements.Add("<span class=\"icon icon--check\">", "✓");
        var pairs = HtmlAgilityHelper.PairsDdDt(htmlDocument.DocumentNode, true, replacements);
    }
    [Fact]
    public async Task NodesWithAttrTest()
    {
        var data = await File.ReadAllTextAsync(@"D:\_Test\PlatformIndependentNuGetPackages\SunamoHtml\NodesWithAttrTest.html");
        var htmlDocument = HtmlAgilityHelper.CreateHtmlDocument();
        htmlDocument.LoadHtml(data);
        var c_products__list = HtmlAgilityHelper.NodeWithAttr(htmlDocument.DocumentNode, true, "div", "class", "c-products__list grid");
        var grid__cells = HtmlAgilityHelper.NodesWithAttr(c_products__list, false, "div", "class", "grid__cell", true);
        Assert.Equal(23, grid__cells.Count);
    }
    /// <summary>
    /// Links are collected from the direct ad blocks only and a block without a link is skipped.
    /// </summary>
    [Fact]
    public void NodesWithAttrFindsAdLinksTest()
    {
        const string ad = "<div class=\"col-xs-12\"><div class=\"poh0 inz\"><div class=\"inz-but clearfix\">{0}</div></div></div>";
        var input = "<div class=\"row inzlist\">"
            + string.Format(ad, "<a href=\"./user/1\">first</a>")
            + string.Format(ad, string.Empty)
            + "<div class=\"col-xs-12\">no wrapper</div>"
            + string.Format(ad, "<a href=\"./user/2\">second</a>")
            + "</div>";
        var htmlDocument = HtmlAgilityHelper.CreateHtmlDocument();
        htmlDocument.LoadHtml(input);

        var urls = new List<string>();
        foreach (var item in HtmlAgilityHelper.NodesWithAttr(htmlDocument.DocumentNode.FirstChild, false, "div", "class", "col-xs-12", false))
        {
            var wrapper = HtmlAgilityHelper.NodeWithAttr(item, false, "div", "class", "poh0", true);
            if (wrapper == null) continue;
            var button = HtmlAgilityHelper.NodeWithAttr(wrapper, true, "div", "class", "inz-but clearfix", false);
            var anchor = HtmlAgilityHelper.Node(button, true, "a");
            if (anchor == null) continue;
            urls.Add(HtmlAssistant.GetValueOfAttribute("href", anchor).TrimStart('.'));
        }

        Assert.Equal(new[] { "/user/1", "/user/2" }, urls);
    }
}
