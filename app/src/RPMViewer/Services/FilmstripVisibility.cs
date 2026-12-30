namespace RPMViewer.Services;
/// <summary>Monotonic, input-driven visibility. Folder polling is not user activity.</summary>
public sealed class FilmstripVisibility
{
 public const double DelaySeconds=5;
 double lastActivity;
 public bool Collapsed {get;private set;}
 public void Touch(double now){lastActivity=now;Collapsed=false;}
 public bool Tick(double now,bool pointerOver)
 {
  if(pointerOver)Touch(now);
  else if(now-lastActivity>=DelaySeconds)Collapsed=true;
  return Collapsed;
 }
}
