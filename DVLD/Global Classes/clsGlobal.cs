using DVLD_Buisness;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Text.RegularExpressions;

namespace DVLD.Global_Classes
{
    internal static class clsGlobal
    {
        public static clsUser CurrentUser;

        public static bool RememberUsernameAndPassword(string UserName, string Password)
        {

            string keyPath = @"SOFTWARE\DVLDSoftware\CurrentUser";

            try
            {
                using(RegistryKey Key = Registry.CurrentUser.CreateSubKey(keyPath))
                {
                    if (Key != null)
                    {
                        Key.SetValue("UserName", UserName, RegistryValueKind.String);
                        Key.SetValue("Password", Password, RegistryValueKind.String);
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

            /*try
            {
                //this will get the current project directory folder.
              //  string currentDirectory = System.IO.Directory.GetCurrentDirectory();


                // Define the path to the text file where you want to save the data
               // string filePath = currentDirectory + "\\data.txt";

                //incase the username is empty, delete the file
                if (UserName == "" || Password =="")
                {
                   
                    return true;

                }

                // concatonate username and passwrod withe seperator.
                string dataToSave = UserName + "#//#" + Password;
               
                string valueName = "LoginInfo";
                Registry.SetValue(keyPath, valueName, dataToSave, RegistryValueKind.String);
                return true;
                // Create a StreamWriter to write to the file
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    // Write the data to the file
                    writer.WriteLine(dataToSave);

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }*/
        }

        public static bool GetStoredCredential(ref string UserName, ref string Password)
        {
            string keyPath = @"SOFTWARE\DVLDSoftware\CurrentUser";
            try
            {
                using (RegistryKey Key = Registry.CurrentUser.OpenSubKey(keyPath))
                {
                    if (Key != null)
                    {
                        UserName=  Key.GetValue("UserName").ToString();
                        Password =Key.GetValue("Password").ToString();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }


            //this will get the stored username and password and will return true if found and false if not found.
           /* try
            {
               /* //gets the current project's directory
               // string currentDirectory = System.IO.Directory.GetCurrentDirectory();

                // Path for the file that contains the credential.
              //  string filePath = currentDirectory + "\\data.txt";

                // Check if the file exists before attempting to read it
              
                    string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLDSoftware";
                    string valueName = "LoginInfo";
                    string value = Registry.GetValue(keyPath, valueName, null) as string;
                if (value != null)
                {
                    string[] result = value.Split(new string[] { "#//#" }, StringSplitOptions.None);
                    UserName = result[0];
                    Password = result[1];
                    return true;

                }
                else
                {
                    return false;
                }
                    // Create a StreamReader to read from the file

                    /*using (StreamReader reader = new StreamReader(filePath))
                    {
                        // Read data line by line until the end of the file
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            //Console.WriteLine(line); // Output each line of data to the console
                            string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

                            UserName = result[0];
                            Password = result[1];
                        }
                        return true;
                    }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }*/

        }

    }
}
