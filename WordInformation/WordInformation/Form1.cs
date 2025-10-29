using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace WordInformation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void ok_Click(object sender, EventArgs e)
        {
            resultBox.Text = ""; // Clear previous result

            string word = inputBox.Text.Trim(); // Get the input word
            if (string.IsNullOrEmpty(word))
            {
                MessageBox.Show("Please enter a word."); // Show a message box for input validation
                return;
            }

            List<string> partsOfSpeech = await GetPartOfSpeech(word);
            if (partsOfSpeech.Any())
            {
                resultBox.Text = string.Join(", ", partsOfSpeech); // Display the parts of speech
            }
            else
            {
                MessageBox.Show("No part of speech found."); // Notify the user if nothing is found
            }
        }

        private async Task<List<string>> GetPartOfSpeech(string word)
        {
            string apiUrl = $"https://api.dictionaryapi.dev/api/v2/entries/en/{word}";

            using (HttpClient client = new HttpClient())
            {
                try
                {
                    var response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = await response.Content.ReadAsStringAsync();
                        var data = JArray.Parse(jsonResponse);

                        if (data.Count > 0)
                        {
                            var meanings = data[0]["meanings"];
                            List<string> partsOfSpeech = new List<string>();

                            if (meanings.HasValues)
                            {
                                for (int i = 0; i < meanings.Count() && i < 3; i++)
                                {
                                    string partOfSpeech = meanings[i]["partOfSpeech"]?.ToString();
                                    if (!string.IsNullOrEmpty(partOfSpeech))
                                    {
                                        partsOfSpeech.Add(partOfSpeech);
                                    }
                                }
                            }

                            return partsOfSpeech; // Return the list of parts of speech
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}"); // Show error in a message box
                }
            }

            return new List<string>(); // Return an empty list if no result
        }
    }
}
