using System;
using System.IO;
using System.Drawing;
using System.Diagnostics;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.Linq;
class Hub : Form {
 string root; TextBox log; Label status; bool busy; string unity;
 Color bg=Color.FromArgb(15,18,24), panel=Color.FromArgb(29,35,45), orange=Color.FromArgb(255,155,52);
 [STAThread] static void Main(){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Application.Run(new Hub());}
 Hub(){root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","..")); Text="CS3 | مرکز توسعه"; Size=new Size(1100,780); MinimumSize=new Size(800,650); StartPosition=FormStartPosition.CenterScreen; BackColor=bg; ForeColor=Color.White; Font=new Font("Segoe UI",11); RightToLeft=RightToLeft.Yes;
 var header=new Label{Text="CS3   |   مرکز توسعه بازی",Dock=DockStyle.Top,Height=75,Font=new Font("Segoe UI",25,FontStyle.Bold),ForeColor=orange,TextAlign=ContentAlignment.MiddleCenter};
 status=new Label{Text="آماده • شاخه توسعه",Dock=DockStyle.Bottom,Height=35,TextAlign=ContentAlignment.MiddleCenter,ForeColor=orange};
 log=new TextBox{Dock=DockStyle.Bottom,Height=190,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=Color.FromArgb(9,12,17),ForeColor=Color.White,RightToLeft=RightToLeft.No,Font=new Font("Consolas",10)};
 var grid=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=5,Padding=new Padding(20)}; for(int i=0;i<3;i++)grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100f/3)); for(int i=0;i<5;i++)grid.RowStyles.Add(new RowStyle(SizeType.Percent,20));
 Add(grid,"آماده‌سازی پروژه",async()=>{await Run("git","lfs install --local");await Run("git","lfs pull");});
 Add(grid,"به‌روزرسانی پروژه",async()=>{await Run("git","pull --ff-only");await Run("git","lfs pull");});
 Add(grid,"باز کردن یونیتی",()=>{Process.Start(Editor(),"-projectPath "+Q(root));return Task.FromResult(0);});
 Add(grid,"تست بازی • Edit Mode",()=>Test("EditMode")); Add(grid,"تست بازی • Play Mode",()=>Test("PlayMode"));
 Add(grid,"ساخت فایل اجرایی بازی",async()=>{Directory.CreateDirectory(Path.Combine(root,"Builds"));await Run(Editor(),"-batchmode -quit -projectPath "+Q(root)+" -executeMethod CS3PrototypeBuild.Build -logFile -");});
 Add(grid,"اجرای بازی",()=>{var p=Path.Combine(root,"Builds","CS3Prototype","CS3.exe");if(!File.Exists(p))throw new Exception("ابتدا بازی را بسازید.");Process.Start(p);return Task.FromResult(0);});
 Add(grid,"وضعیت تغییرات تیم",async()=>{await Run("git","status -sb");await Run("git","log -5 --oneline");});
 Add(grid,"بررسی سلامت پروژه",async()=>{await Run("git","fsck --no-dangling");await Run("git","lfs version");Write("Unity: "+Editor());});
 Add(grid,"اتصال MCP",()=>Run("powershell.exe","-NoProfile -Command \"Test-NetConnection 127.0.0.1 -Port 8081 | Select-Object TcpTestSucceeded\""));
 Add(grid,"باز کردن گیت‌هاب",()=>{Process.Start("https://github.com/arad-afray/cs3");return Task.FromResult(0);});
 Add(grid,"انتخاب مسیر یونیتی",()=>{using(var d=new OpenFileDialog{Filter="Unity.exe|Unity.exe"})if(d.ShowDialog()==DialogResult.OK){unity=d.FileName;File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"unity.local.txt"),unity);}return Task.FromResult(0);});
  Add(grid,"نصب و آپدیت بازی",()=>Run("powershell.exe","-NoProfile -ExecutionPolicy Bypass -File "+Q(Path.Combine(root,"Tools","DevelopmentHub","VersionManager.ps1"))+" -Action Install"));
 Add(grid,"اجرای نسخه نصب‌شده",()=>Run("powershell.exe","-NoProfile -ExecutionPolicy Bypass -File "+Q(Path.Combine(root,"Tools","DevelopmentHub","VersionManager.ps1"))+" -Action Play"));
 Add(grid,"ساخت و انتشار نسخه جدید",()=>Run("powershell.exe","-NoProfile -ExecutionPolicy Bypass -File "+Q(Path.Combine(root,"Tools","DevelopmentHub","VersionManager.ps1"))+" -Action Publish"));
 Controls.Add(grid);Controls.Add(log);Controls.Add(status);Controls.Add(header);Write(root);
 }
 void Add(TableLayoutPanel g,string title,Func<Task> action){var b=new Button{Text=title,Dock=DockStyle.Fill,Margin=new Padding(8),FlatStyle=FlatStyle.Flat,BackColor=panel,ForeColor=Color.White,Cursor=Cursors.Hand,Font=new Font("Segoe UI",13,FontStyle.Bold)};b.FlatAppearance.BorderColor=Color.FromArgb(60,70,85);b.FlatAppearance.MouseOverBackColor=Color.FromArgb(55,43,32);b.Click+=async(s,e)=>{if(busy)return;busy=true;status.Text="در حال اجرا: "+title;try{await action();status.Text="عملیات موفق";}catch(Exception ex){Write(ex.Message);status.Text="خطا در عملیات";}finally{busy=false;}};g.Controls.Add(b);}
 void Write(string s){if(IsDisposed)return;if(InvokeRequired){BeginInvoke(new Action<string>(Write),s);return;}log.AppendText(s+Environment.NewLine);}
 string Q(string s){return "\""+s+"\"";}
 string Editor(){if(File.Exists(unity))return unity;var cfg=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"unity.local.txt");if(File.Exists(cfg)){unity=File.ReadAllText(cfg).Trim();if(File.Exists(unity))return unity;}var ver=File.ReadAllLines(Path.Combine(root,"ProjectSettings","ProjectVersion.txt"))[0].Split(':')[1].Trim();unity=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),"Unity","Hub","Editor",ver,"Editor","Unity.exe");if(!File.Exists(unity))throw new Exception("مسیر یونیتی را انتخاب کنید.");return unity;}
 Task Test(string mode){var output=Path.Combine(root,"Logs");Directory.CreateDirectory(output);return Run(Editor(),"-batchmode -projectPath "+Q(root)+" -runTests -testPlatform "+mode+" -testResults "+Q(Path.Combine(output,mode+".xml"))+" -logFile -");}
 Task Run(string exe,string args){return Task.Run(()=>{Write("> "+exe+" "+args);using(var p=new Process()){p.StartInfo=new ProcessStartInfo(exe,args){WorkingDirectory=root,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};p.OutputDataReceived+=(s,e)=>{if(e.Data!=null)Write(e.Data);};p.ErrorDataReceived+=(s,e)=>{if(e.Data!=null)Write(e.Data);};p.Start();p.BeginOutputReadLine();p.BeginErrorReadLine();p.WaitForExit();if(p.ExitCode!=0)throw new Exception("Exit code: "+p.ExitCode);}});}
}


