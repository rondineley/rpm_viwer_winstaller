namespace RPMViewer.Services;

/// <summary>Routes an active video drag without swallowing input aimed at other windows.</summary>
public sealed class VideoDragState
{
 public enum Action { None, Cancel, Move, End }
 public readonly record struct Decision(Action Kind,bool Consume);
 public nint Owner {get;private set;}
 public void Start(nint owner)=>Owner=owner;
 public void Cancel()=>Owner=0;
 public Decision Route(uint message,bool ownerEnabled,bool sameRoot,bool leftPressed)
 {
  if(Owner==0)return default;
  // An overlay button, modal window, focus change or missed release ends the
  // gesture. The event must still reach its real target (especially the X).
  if(!ownerEnabled||!sameRoot||(message==0x0200&&!leftPressed)||message==0x0201)
  {Owner=0;return new(Action.Cancel,false);}
  if(message==0x0202){Owner=0;return new(Action.End,true);}
  return message==0x0200?new(Action.Move,false):default;
 }
}
