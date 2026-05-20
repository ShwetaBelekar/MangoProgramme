using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

public class Program
{
    private static void Main(string[] args)
    {
        IWebDriver driver = new ChromeDriver();
        driver.Navigate().GoToUrl("http://localhost:3000/");
        //driver means chrome browser and Manage is a method so use () Manage means what you wnat to manage is window and window is an option
        driver.Manage().Window.Maximize();
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Log In']"));
        loginButton.Click();

        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        IWebElement emailTextbox = driver.FindElement(By.XPath("//input[@placeholder='Enter your email address']"));
        emailTextbox.SendKeys("moneytony@ymail.com");
        Thread.Sleep(2000);
        IWebElement passwordTextbox = driver.FindElement(By.XPath("//input[@placeholder='Enter password...']"));
        passwordTextbox.SendKeys("Tonymoney@2025");

        IWebElement looginButton = driver.FindElement(By.XPath("//button[@type='submit' and text()='Log in']"));
        looginButton.Click();
        Thread.Sleep(2000);
        IWebElement imageButton = driver.FindElement(By.XPath("//img[@alt='Tonymoney']"));
        imageButton.Click();
        Thread.Sleep(2000);
        IWebElement imageName = driver.FindElement(By.XPath("//p[text()='Tonymoney']"));

        if (imageName.Text == "Tonymoney")
        {
            Console.WriteLine("User has logged in successfully. Test Passed!");
        }
        else
        {
            Console.WriteLine("User has not logged in. Test Failed!");
        }






    }
}