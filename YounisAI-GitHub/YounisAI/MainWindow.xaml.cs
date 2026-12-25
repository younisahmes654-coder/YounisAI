using System;using System.IO;using System.Windows;using System.Windows.Input;using Microsoft.Win32;
namespace YounisAI{public partial class MainWindow:Window{
private readonly AiService _ai=new(); private readonly AutomationService _auto=new();
public MainWindow(){InitializeComponent(); _ai.EnsureModel();}
private async void Send_Click(object s,RoutedEventArgs e)=>await Send();
private async void Input_KeyDown(object s,KeyEventArgs e){if(e.Key==Key.Enter)await Send();}
private async System.Threading.Tasks.Task Send(){var q=InputBox.Text.Trim(); if(q=="")return; InputBox.Clear();
ChatText.Text+= "\n\nYou: "+q+"\n\nYOUNIS AI: ";
if(q.StartsWith("open ",StringComparison.OrdinalIgnoreCase)){ChatText.Text+=_auto.OpenApp(q[5..]);return;}
try{await foreach(var t in _ai.StreamAsync(q)) ChatText.Text+=t;}catch(Exception ex){ChatText.Text+="Model not found. Place qwen2.5-1.5b-q4.gguf in %AppData%\\YounisAI\\Models or configure Online API in Settings. "+ex.Message;}}
private void NewChat_Click(object s,RoutedEventArgs e)=>ChatText.Text="New chat started.";
private void Voice_Click(object s,RoutedEventArgs e){var v=new VoiceService(); v.Listen(t=>Dispatcher.Invoke(()=>InputBox.Text=t));}
private void File_Click(object s,RoutedEventArgs e){var d=new OpenFileDialog(); if(d.ShowDialog()==true) ChatText.Text+="\n\nFile: "+d.FileName+"\n"+FileService.Read(d.FileName);}
private void Settings_Click(object s,RoutedEventArgs e)=>MessageBox.Show("Settings: Online API endpoint, model and API key are stored encrypted with Windows DPAPI in SettingsService.cs","YOUNIS AI");
}}