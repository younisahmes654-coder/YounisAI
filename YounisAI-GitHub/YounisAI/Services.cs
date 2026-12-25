using System;using System.Diagnostics;using System.IO;using System.Security.Cryptography;using System.Speech.Recognition;using System.Speech.Synthesis;using UglyToad.PdfPig;
namespace YounisAI{
public class AutomationService{public string OpenApp(string n){try{Process.Start(new ProcessStartInfo(n){UseShellExecute=true});return "Opened "+n;}catch{return "Could not open "+n;}}
public bool Confirm(string a)=>System.Windows.MessageBox.Show(a,"Confirm",System.Windows.MessageBoxButton.YesNo)==System.Windows.MessageBoxResult.Yes;}
public class VoiceService{public void Listen(Action<string> cb){var r=new SpeechRecognitionEngine();r.LoadGrammar(new DictationGrammar());r.SetInputToDefaultAudioDevice();r.SpeechRecognized+=(s,e)=>cb(e.Result.Text);r.RecognizeAsync(RecognizeMode.Single);}
public void Speak(string t)=>new SpeechSynthesizer().SpeakAsync(t);}
public static class FileService{public static string Read(string p){if(p.EndsWith(".pdf",StringComparison.OrdinalIgnoreCase)){using var d=PdfDocument.Open(p);string s="";foreach(var pg in d.GetPages())s+=pg.Text+"\n";return s[..Math.Min(8000,s.Length)];}return File.ReadAllText(p);}}
public static class SettingsService{public static void SaveKey(string k){string d=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"YounisAI");Directory.CreateDirectory(d);File.WriteAllBytes(Path.Combine(d,"key.bin"),ProtectedData.Protect(System.Text.Encoding.UTF8.GetBytes(k),null,DataProtectionScope.CurrentUser));}}
}
