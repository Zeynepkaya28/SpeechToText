using System;
using System.Globalization;
using System.Speech.Recognition;
using System.Windows.Forms;
using NAudio.Wave;
using System.IO;


namespace SpeechToText
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {


        private WaveInEvent waveIn;
        private MemoryStream audioStream;
        private SpeechRecognitionEngine recognizer;
        private bool isRecognizing = false;

        public Form1(bool isRecognizing) : this()
        {
            this.isRecognizing = isRecognizing;
        }

        public Form1()
        {
            InitializeComponent();
            LoadLanguages();
            StatusTextBox.Text = "Ready";
        }

        private void LoadLanguages()
        {
            ComboLanguage.Items.Add("English (en-US)");
            ComboLanguage.SelectedIndex = 0;
        }

        private void StartButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (isRecognizing) return;

                string lang = "en-US";
                recognizer = new SpeechRecognitionEngine(new CultureInfo(lang));
                recognizer.SetInputToDefaultAudioDevice();
                recognizer.LoadGrammar(new DictationGrammar());
                recognizer.SpeechRecognized += Recognizer_SpeechRecognized;
                recognizer.RecognizeAsync(RecognizeMode.Multiple);

                
                waveIn = new WaveInEvent();
                waveIn.WaveFormat = new WaveFormat(16000, 1); 
                waveIn.DataAvailable += WaveIn_DataAvailable;
                audioStream = new MemoryStream();
                waveIn.StartRecording();

                isRecognizing = true;
                StatusTextBox.Text = "Listening & Recording...";
            }
            catch (Exception ex)
            {
                StatusTextBox.Text = "Error: " + ex.Message;
            }
        }

        private void Recognizer_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            SpeechTextBox.AppendText(e.Result.Text + " ");
            StatusTextBox.Text = "Recognized: " + e.Result.Text;
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog save = new SaveFileDialog
                {
                    Filter = "Text Files|*.txt",
                    Title = "Save Speech Result",
                    FileName = "SpeechResult.txt"
                };

                if (save.ShowDialog() == DialogResult.OK)
                {
                   
                    System.IO.File.WriteAllText(save.FileName, SpeechTextBox.Text);

                    
                    string audioFilePath = Path.ChangeExtension(save.FileName, ".wav");
                    audioStream.Position = 0;
                    using (var writer = new WaveFileWriter(audioFilePath, new WaveFormat(16000, 1)))
                    {
                        audioStream.CopyTo(writer);
                    }

                    StatusTextBox.Text = "Saved text & audio";
                }
            }
            catch (Exception ex)
            {
                StatusTextBox.Text = "Save error: " + ex.Message;
            }
        }


        private void CopyButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(SpeechTextBox.Text))
            {
                Clipboard.SetText(SpeechTextBox.Text);
                StatusTextBox.Text = "Copied to clipboard";
            }
            else
            {
                StatusTextBox.Text = "Nothing to copy!";
            }
        }

        private void StopButton_Click(object sender, EventArgs e)
        {
            if (recognizer != null && isRecognizing)
            {
                recognizer.RecognizeAsyncStop();
                isRecognizing = false;

                
                waveIn.StopRecording();
                waveIn.Dispose();
                waveIn = null;

                StatusTextBox.Text = "Stopped";
            }
        }
        private void WaveIn_DataAvailable(object sender, WaveInEventArgs e)
        {
            audioStream.Write(e.Buffer, 0, e.BytesRecorded);
        }
    }
}
