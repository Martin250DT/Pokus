using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatHealthcareWinForms
{
    public partial class MainForm : Form
    {
        private readonly string _initialQuestion;
        private readonly List<MessageItem> _messages = new List<MessageItem>();

        public MainForm(string initialQuestion)
        {
            InitializeComponent();
            _initialQuestion = initialQuestion;
            if (!string.IsNullOrWhiteSpace(_initialQuestion))
            {
                txtPrompt.Text = _initialQuestion;
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendPromptAsync();
        }

        private async Task SendPromptAsync()
        {
            var prompt = txtPrompt.Text.Trim();
            if (string.IsNullOrWhiteSpace(prompt))
            {
                MessageBox.Show("Zadajte otázku.", "Upozornenie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var apiKey = txtApiKey.Text.Trim();
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                MessageBox.Show("Zadajte OpenAI API kľúč.", "Upozornenie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnSend.Enabled = false;
            try
            {
                AddMessage("Používateľ", prompt, Color.Navy);
                _messages.Add(new MessageItem { Role = "user", Content = prompt });
                txtPrompt.Clear();

                var responseContent = await CallChatApiAsync(apiKey);
                AddMessage("Asistent", responseContent, Color.DarkGreen);
                _messages.Add(new MessageItem { Role = "assistant", Content = responseContent });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Chyba pri komunikácii: {ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }

        private async Task<string> CallChatApiAsync(string apiKey)
        {
            var baseUrl = ConfigurationManager.AppSettings["OpenAIBaseUrl"];
            var chatPath = ConfigurationManager.AppSettings["OpenAIChatPath"];
            var model = ConfigurationManager.AppSettings["OpenAIModel"];
            var healthcareProfile = ConfigurationManager.AppSettings["OpenAIHealthcareProfile"];

            if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(chatPath) || string.IsNullOrWhiteSpace(model))
            {
                throw new InvalidOperationException("Skontrolujte App.config (OpenAIBaseUrl, OpenAIChatPath, OpenAIModel).");
            }

            var requestBody = new ChatCompletionRequest
            {
                Model = model,
                Messages = _messages,
                Metadata = new MetadataItem { Profile = healthcareProfile }
            };

            using (var httpClient = new HttpClient())
            {
                httpClient.BaseAddress = new Uri(baseUrl);
                httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);

                var jsonPayload = SerializeJson(requestBody);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(chatPath, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException($"API vrátila chybu {(int)response.StatusCode}: {responseJson}");
                }

                var parsed = DeserializeJson<ChatCompletionResponse>(responseJson);
                var assistantMessage = parsed?.Choices?[0]?.Message?.Content;
                if (string.IsNullOrWhiteSpace(assistantMessage))
                {
                    throw new InvalidOperationException("Nepodarilo sa prečítať odpoveď modelu.");
                }

                return assistantMessage;
            }
        }

        private static string SerializeJson<T>(T value)
        {
            using (var stream = new System.IO.MemoryStream())
            {
                var serializer = new DataContractJsonSerializer(typeof(T));
                serializer.WriteObject(stream, value);
                return Encoding.UTF8.GetString(stream.ToArray());
            }
        }

        private static T DeserializeJson<T>(string json)
        {
            using (var stream = new System.IO.MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                var serializer = new DataContractJsonSerializer(typeof(T));
                return (T)serializer.ReadObject(stream);
            }
        }

        private void AddMessage(string author, string text, Color color)
        {
            rtbConversation.SelectionStart = rtbConversation.TextLength;
            rtbConversation.SelectionLength = 0;
            rtbConversation.SelectionColor = color;
            rtbConversation.AppendText($"{author}: {text}{Environment.NewLine}{Environment.NewLine}");
            rtbConversation.SelectionColor = rtbConversation.ForeColor;
            rtbConversation.ScrollToCaret();
        }

        private void btnExportRtf_Click(object sender, EventArgs e)
        {
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "RTF súbor|*.rtf";
                saveDialog.Title = "Uložiť komunikáciu";
                saveDialog.FileName = $"chat-export-{DateTime.Now:yyyyMMdd-HHmm}.rtf";

                if (saveDialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                rtbConversation.SaveFile(saveDialog.FileName, RichTextBoxStreamType.RichText);
                MessageBox.Show("Komunikácia bola exportovaná do RTF.", "Hotovo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!string.IsNullOrWhiteSpace(_initialQuestion))
            {
                await SendPromptAsync();
            }
        }
    }

    [DataContract]
    public class ChatCompletionRequest
    {
        [DataMember(Name = "model")]
        public string Model { get; set; }

        [DataMember(Name = "messages")]
        public List<MessageItem> Messages { get; set; }

        [DataMember(Name = "metadata")]
        public MetadataItem Metadata { get; set; }
    }

    [DataContract]
    public class MessageItem
    {
        [DataMember(Name = "role")]
        public string Role { get; set; }

        [DataMember(Name = "content")]
        public string Content { get; set; }
    }

    [DataContract]
    public class MetadataItem
    {
        [DataMember(Name = "profile")]
        public string Profile { get; set; }
    }

    [DataContract]
    public class ChatCompletionResponse
    {
        [DataMember(Name = "choices")]
        public List<ChoiceItem> Choices { get; set; }
    }

    [DataContract]
    public class ChoiceItem
    {
        [DataMember(Name = "message")]
        public MessageItem Message { get; set; }
    }
}
