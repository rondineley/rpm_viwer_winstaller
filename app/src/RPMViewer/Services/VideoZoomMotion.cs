namespace RPMViewer.Services;

/// <summary>One animated scale; translation is derived from the cursor anchor every frame.</summary>
public sealed class VideoZoomMotion
{
 double value,velocity,target,anchorX,anchorY,sourceX,sourceY;
 public bool Active {get;private set;}
 public void Stop(){Active=false;velocity=0;}
 public void Wheel(double scale,double x,double y,int delta,double ax,double ay,double maximum)
 {
  if(delta==0)return;
  double destination=Active&&Math.Sign(delta)==Math.Sign(target-value)?Math.Exp(target):scale;
  destination=MediaZoomGeometry.At(destination,0,0,0,0,delta,maximum).Scale;
  value=Math.Log(scale);
  double next=Math.Log(destination);
  if(!Active||Math.Sign(next-value)!=Math.Sign(velocity))velocity=0;
  target=next;anchorX=ax;anchorY=ay;
  sourceX=(ax-x)/scale;sourceY=(ay-y)/scale;
  Active=Math.Abs(target-value)>1e-8;
 }
 public (double Scale,double X,double Y) Step(double seconds)
 {
  if(Active)
  {
   // Exact damped response in logarithmic scale: equal wheel increments feel equal
   // at every magnification, and scale/position cannot acquire different easing.
   double dt=Math.Clamp(seconds,0,.1),frequency=18,error=value-target;
   double c=velocity+frequency*error,e=Math.Exp(-frequency*dt);
   double next=target+(error+c*dt)*e;
   velocity=(velocity-frequency*c*dt)*e;value=next;
   if(Math.Abs(target-value)<1e-5&&Math.Abs(velocity)<1e-4)
   {value=target;Stop();}
  }
  double scale=Math.Exp(value);
  return (scale,anchorX-sourceX*scale,anchorY-sourceY*scale);
 }
}
