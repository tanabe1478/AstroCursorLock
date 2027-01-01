using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
[assembly:System.Reflection.AssemblyVersion("1.1.0.0")]
[assembly:System.Reflection.AssemblyProduct("AstroCursorLock")]

partial class LockWindow {
 static bool ja=CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="ja";
 static string L(string jp,string en){return ja?jp:en;}
 Form panel;
 Label state;
 Button toggle;
 int shortcut=10;
 readonly ToolStripMenuItem settings=new ToolStripMenuItem(),quit=new ToolStripMenuItem();
 void RefreshLock(){
  string status=UpdateClip();string label="AstroCursorLock - "+status;
  if(tray.Text!=label){tray.Text=label;Text=label;}
  if(panel!=null && !panel.IsDisposed && state.Text!=status)state.Text=status;
 }
 void Labels(){
  string text=paused?L("再開","Resume"):L("一時停止","Pause");
  pause.Text=text+(hotkey?"   Ctrl+Alt+F"+shortcut:"");
  settings.Text=L("設定…","Settings…");quit.Text=L("終了","Exit");
  if(toggle!=null && !toggle.IsDisposed)toggle.Text=text;
 }
 void Toggle(){paused=!paused;Labels();RefreshLock();}
 bool Register(int key){
  if(hotkey && key==shortcut)return true;
  if(hotkey)UnregisterHotKey(Handle,1);
  hotkey=RegisterHotKey(Handle,1,0x4003,(int)Keys.F1+key-1);
  if(hotkey){shortcut=key;return true;}
  if(key!=shortcut)hotkey=RegisterHotKey(Handle,1,0x4003,(int)Keys.F1+shortcut-1);
  return false;
 }
 void InitTray(){
  Register(10);
  var menu=new ContextMenuStrip();menu.Items.AddRange(new ToolStripItem[]{settings,pause,quit});
  settings.Click+=(s,e)=>ShowPanel();pause.Click+=(s,e)=>Toggle();quit.Click+=(s,e)=>Close();
  tray.ContextMenuStrip=menu;tray.Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
  tray.DoubleClick+=(s,e)=>Toggle();Labels();RefreshLock();tray.Visible=true;
  tray.ShowBalloonTip(3500,"AstroCursorLock",L("起動しました。通知アイコンを右クリックすると設定と終了を選べます。","Running. Right-click the tray icon for settings or exit."),ToolTipIcon.Info);
 }
 void ShowPanel(){
  if(panel!=null&&!panel.IsDisposed){panel.Activate();return;}
  panel=new Form {Text="AstroCursorLock 1.1",Icon=tray.Icon,StartPosition=FormStartPosition.CenterScreen,
   AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,MaximizeBox=false,FormBorderStyle=FormBorderStyle.FixedDialog,
   Font=SystemFonts.MessageBoxFont,BackColor=Color.FromArgb(19,33,58),ForeColor=Color.White};
  var grid=new TableLayoutPanel{AutoSize=true,ColumnCount=2,Padding=new Padding(18)};
  panel.Controls.Add(grid);
  state=new Label{AutoSize=true,Anchor=AnchorStyles.Left,ForeColor=Color.Aquamarine};
  toggle=new Button{AutoSize=true,FlatStyle=FlatStyle.System};toggle.Click+=(s,e)=>Toggle();
  var lang=new Button{FlatStyle=FlatStyle.System,Text=ja?"English":"日本語",AutoSize=true};
  lang.Click+=(s,e)=>{ja=!ja;panel.Close();Labels();ShowPanel();};
  var keys=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=180};
  for(int i=8;i<=11;i++)keys.Items.Add("Ctrl + Alt + F"+i);
  keys.SelectedIndex=hotkey?shortcut-8:-1;
  keys.SelectionChangeCommitted+=(s,e)=>{
   if(!Register(keys.SelectedIndex+8)){
    keys.SelectedIndex=hotkey?shortcut-8:-1;
    MessageBox.Show(panel,L("このキーは使用できません。","Shortcut unavailable."));
   }Labels();
  };
  grid.Controls.Add(new Label{Text="ASTRONEER  ·  Steam",AutoSize=true});grid.Controls.Add(state);
  grid.Controls.Add(new Label{Text=L("切り替えキー","Shortcut"),AutoSize=true});grid.Controls.Add(keys);
  var note=new Label{AutoSize=true,Text=L("設定は終了まで有効です。× で通知領域に戻ります。","Session only. Close this window to keep running in the tray.")};
  grid.Controls.Add(note);grid.SetColumnSpan(note,2);
  grid.Controls.Add(lang);grid.Controls.Add(toggle);
  foreach(Control c in grid.Controls){c.Margin=new Padding(7);if(c is Button){c.BackColor=Color.Aquamarine;c.ForeColor=Color.MidnightBlue;}}
  Labels();RefreshLock();panel.Show();
 }
}
