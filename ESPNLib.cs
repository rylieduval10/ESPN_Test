using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;
using System.Threading;
using SeleniumExtras.WaitHelpers;


public class ESPNLib
{
    public bool FillESPNSWID(string username, string password, ref string? swid, ref string? s2)
    {
        bool success = false;
        IWebDriver driver = new ChromeDriver();
        try
        {
            // go to ESPN login page
            driver.Navigate().GoToUrl("https://www.espn.com/login");

            // wait for the login to load
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.Id("disneyid-iframe")));

            //fill username field
            IWebElement usernameField = wait.Until(ExpectedConditions.ElementIsVisible(By.CssSelector("input[type='email']")));
            usernameField.SendKeys(username);

            //fill password field
            IWebElement passwordField = driver.FindElement(By.CssSelector("input[type='password']"));
            passwordField.SendKeys(password);

            // click login button
            IWebElement loginButton = driver.FindElement(By.CssSelector("button[type='submit']"));
            loginButton.Click();

            // wait for page to respond
            Thread.Sleep(3000);

            // check the current state after login attempt
            bool loginSuccessful = false;
            bool needs2FA = false;

            try
            {
                // check if we've successfully logged in by looking for redirect
                var currentUrl = driver.Url;
                var pageSource = driver.PageSource.ToLower();
                
                // check if we were redirected away from login (successful login)
                if (!currentUrl.Contains("login") && currentUrl.Contains("espn.com"))
                {
                    loginSuccessful = true;
                }
                // check if we are still in login flow but need verification
                else
                {
                    // look for 2FA/verification indicators in the page
                    var twoFactorKeywords = new[]
                    {
                        "verification code",
                        "check your email",
                        "enter the code",
                        "two-factor",
                        "authenticate",
                        "verify your identity",
                        "security code",
                        "confirm your identity"
                    };

                    needs2FA = twoFactorKeywords.Any(keyword => pageSource.Contains(keyword));

                    // and also check for verification input fields
                    if (!needs2FA)
                    {
                        var twoFactorSelectors = new[]
                        {
                            "input[type='text'][placeholder*='code']",
                            "input[type='text'][placeholder*='Code']",
                            "input[name*='code']",
                            "input[id*='code']",
                            "input[class*='code']",
                            "input[placeholder*='verification']",
                            "input[placeholder*='Verification']"
                        };

                        foreach (var selector in twoFactorSelectors)
                        {
                            try
                            {
                                var element = driver.FindElement(By.CssSelector(selector));
                                if (element.Displayed && element.Enabled)
                                {
                                    needs2FA = true;
                                    break;
                                }
                            }
                            catch (NoSuchElementException)
                            {
                                continue;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error checking login state: {ex.Message}");
            }

            // handle 2FA if needed
            if (needs2FA && !loginSuccessful)
            {
                Console.WriteLine("\n2FA verification detected. Please check your email for a verification code.");
                Console.Write("Enter the verification code: ");
                string verificationCode = Console.ReadLine() ?? "";
                
                if (!string.IsNullOrEmpty(verificationCode))
                {
                    try
                    {
                        // try to find and fill the verification code field
                        IWebElement codeField = null;
                        var codeSelectors = new[]
                        {
                            "input[type='text'][placeholder*='code' i]",
                            "input[type='text'][placeholder*='verification' i]",
                            "input[name*='code' i]",
                            "input[id*='code' i]",
                            "input[class*='code' i]",
                            "input[type='text']:not([type='email']):not([type='password'])"
                        };

                        foreach (var selector in codeSelectors)
                        {
                            try
                            {
                                codeField = driver.FindElement(By.CssSelector(selector));
                                if (codeField.Displayed && codeField.Enabled)
                                {
                                    break;
                                }
                                codeField = null;
                            }
                            catch (NoSuchElementException)
                            {
                                continue;
                            }
                        }

                        if (codeField != null)
                        {
                            Console.WriteLine("Entering verification code...");
                            codeField.Clear();
                            codeField.SendKeys(verificationCode);
                            
                            // submit button
                            IWebElement submitButton = null;
                            var submitSelectors = new[]
                            {
                                "button[type='submit']",
                                "input[type='submit']",
                                "button:contains('Verify')",
                                "button:contains('Continue')",
                                "button:contains('Submit')",
                                "button[class*='submit']",
                                "button[class*='continue']",
                                "button[class*='verify']"
                            };

                            foreach (var selector in submitSelectors)
                            {
                                try
                                {
                                    submitButton = driver.FindElement(By.CssSelector(selector));
                                    if (submitButton.Displayed && submitButton.Enabled)
                                    {
                                        break;
                                    }
                                    submitButton = null;
                                }
                                catch (NoSuchElementException)
                                {
                                    continue;
                                }
                            }

                            if (submitButton != null)
                            {
                                submitButton.Click();
                                Console.WriteLine("Verification code submitted.");
                            }
                            else
                            {
                                // try pressing Enter on the code field
                                codeField.SendKeys(Keys.Enter);
                                Console.WriteLine("Verification code submitted (Enter key).");
                            }

                            // wait for verification to complete
                            Thread.Sleep(3000);
                        }
                        else
                        {
                            Console.WriteLine("Could not find verification code input field.");
                            Console.WriteLine("Please complete verification manually in the browser and press Enter when done...");
                            Console.ReadLine();
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error entering verification code: {ex.Message}");
                        Console.WriteLine("Please complete verification manually in the browser and press Enter when done...");
                        Console.ReadLine();
                    }
                }
                else
                {
                    Console.WriteLine("No verification code provided. Please complete verification manually and press Enter when done...");
                    Console.ReadLine();
                }
            }

            // go back to default content
            try
            {
                driver.SwitchTo().DefaultContent();
            }
            catch (Exception) { }

            // wait for successful login
            Console.WriteLine("Waiting for login completion...");
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
            
            try
            {
                // wait until we are redirected away from login page
                wait.Until(driver => 
                {
                    var url = driver.Url;
                    return url.Contains("espn.com") && !url.Contains("login") && !url.Contains("signin");
                });
                Console.WriteLine("Login completed successfully.");
            }
            catch (WebDriverTimeoutException)
            {
                Console.WriteLine("Login may not have completed fully, but proceeding to extract cookies...");
            }

            // extract SWID and espn_s2 cookies
            var cookies = driver.Manage().Cookies.AllCookies;
            Console.WriteLine($"Found {cookies.Count} cookies total.");

            foreach (var cookie in cookies)
            {
                if (cookie.Name.Equals("SWID", StringComparison.OrdinalIgnoreCase))
                {
                    swid = cookie.Value;
                    Console.WriteLine("SWID cookie found.");
                }
                else if (cookie.Name.Equals("espn_s2", StringComparison.OrdinalIgnoreCase))
                {
                    s2 = cookie.Value;
                    Console.WriteLine("ESPN_S2 cookie found.");
                }
            }

            if (!string.IsNullOrEmpty(swid) && !string.IsNullOrEmpty(s2))
            {
                success = true;
            }
            else
            {
                Console.WriteLine("Failed to extract required cookies (SWID and/or espn_s2).");
                Console.WriteLine("Available cookies:");
                foreach (var cookie in cookies.Take(10)) 
                {
                    Console.WriteLine($"  {cookie.Name}: {cookie.Value.Substring(0, Math.Min(50, cookie.Value.Length))}...");
                }
                if (cookies.Count > 10)
                {
                    Console.WriteLine($"  ... and {cookies.Count - 10} more cookies");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }
        }
        finally
        {
            try
            {
                driver.Quit();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing browser: {ex.Message}");
            }
        }

        return success;
    }
}