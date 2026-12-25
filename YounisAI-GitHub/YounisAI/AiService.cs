using System;using System.Collections.Generic;using System.IO;using System.Net.Http;using System.Text;using System.Text.Json;using LLama;using LLama.Common;
namespace YounisAI{public class AiService{
public string ModelPath=>Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"YounisAI","Models","qwen2.5-1.5b-q4.gguf");
public void EnsureModel(){Directory.CreateDirectory(Path.GetDirectoryName(ModelPath)!);}
public async IAsyncEnumerable<string> StreamAsync(string prompt){
if(!File.Exists(ModelPath)){yield return "[Offline model missing]";yield break;}
var p=new ModelParams(ModelPath){ContextSize=2048,GpuLayerCount=0,Threads=4};
using var weights=LLamaWeights.LoadFromFile(p); using var ctx=weights.CreateContext(p);
var ex=new InteractiveExecutor(ctx);
await foreach(var t in ex.InferAsync("You are YOUNIS AI. Reply in user language (English/Urdu/Roman Urdu).\nUser: "+prompt+"\nAssistant:",new InferenceParams{MaxTokens=512,AntiPrompts=new List<string>{"User:"}})) yield return t;
}}}