using System.Collections.Generic;
using System.Linq;
using Aquality.Selenium.Browsers;
using Aquality.Selenium.Configurations;
using Aquality.Selenium.Elements.Interfaces;
using OpenQA.Selenium;

namespace Aquality.Selenium.Tests.Integration.TestApp.TheInternet.Forms
{
    internal class InfiniteScrollForm : TheInternetForm
    {
        public InfiniteScrollForm() : base(By.XPath("//div[@id='content' and .//h3[contains(.,'Infinite Scroll')]]"), "Infinite Scroll")
        {
        }

        protected override string UrlPart => "infinite_scroll";

        public IList<ILabel> ExampleLabels => ElementFactory.FindElements<ILabel>(By.XPath("//div[contains(@class,'jscroll-added')]"));

        public ILabel LastExampleLabel => ExampleLabels.Last();

        public ILabel ScrollableLabel => ElementFactory.GetLabel(By.TagName("html"), "Scrollable (html)");

        public ILabel Footer => ElementFactory.GetLabel(By.Id("page-footer"), "Footer");

        public void WaitForPageToLoad()
        {
            var examplesCount = ExampleLabels.Count;
            AqualityServices.ConditionalWait.WaitFor(() => examplesCount != ExampleLabels.Count, AqualityServices.Get<ITimeoutConfiguration>().Script);
        }
    }
}
