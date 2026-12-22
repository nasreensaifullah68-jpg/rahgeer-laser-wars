package com.rahgeer.laserwars;

import android.app.Activity;
import android.os.Bundle;
import android.graphics.*;
import android.view.*;
import java.util.*;

public class MainActivity extends Activity {
 @Override public void onCreate(Bundle b){super.onCreate(b); getWindow().getDecorView().setSystemUiVisibility(5894|1024|512|4096); setContentView(new Arena());}
 class Arena extends View {
  Paint p=new Paint(3); Random rnd=new Random(); float px=.5f,py=.55f,joyX,joyY; boolean moving,fire; int score=0,health=100,difficulty=1; long last=System.currentTimeMillis(); ArrayList<Bot> bots=new ArrayList<>(); ArrayList<Shot> shots=new ArrayList<>();
  Arena(){super(MainActivity.this);setLayerType(View.LAYER_TYPE_SOFTWARE,null); reset();}
  void reset(){score=0;health=100;shots.clear();bots.clear();for(int i=0;i<5;i++)bots.add(new Bot(.15f+rnd.nextFloat()*.7f,.15f+rnd.nextFloat()*.6f));}
  void color(Canvas c,int col,float l,float t,float r,float b){p.setColor(col);c.drawRect(l,t,r,b,p);}
  protected void onDraw(Canvas c){super.onDraw(c);float w=getWidth(),h=getHeight(); long now=System.currentTimeMillis();float dt=Math.min(.05f,(now-last)/1000f);last=now;
   c.drawColor(Color.rgb(12,20,31)); p.setColor(Color.rgb(25,42,52)); for(int x=0;x<w;x+=64)for(int y=0;y<h;y+=64)c.drawRect(x+2,y+2,x+60,y+60,p);
   p.setColor(Color.rgb(57,75,79)); for(int i=0;i<7;i++)c.drawRoundRect(w*(.12f+i*.12f),h*.35f,w*(.18f+i*.12f),h*.43f,10,10,p);
   if(moving){px+=joyX*dt*.42f;py+=joyY*dt*.42f;px=Math.max(.04f,Math.min(.96f,px));py=Math.max(.12f,Math.min(.9f,py));}
   for(Bot b:bots){float dx=px-b.x,dy=py-b.y,d=(float)Math.hypot(dx,dy); if(d>.02){b.x+=dx/d*dt*(.08f+difficulty*.025f);b.y+=dy/d*dt*(.08f+difficulty*.025f);} if(d<.10f&&rnd.nextFloat()<dt*(.25f+difficulty*.2f))health-=1;
    p.setColor(Color.rgb(245,75,78));c.drawCircle(b.x*w,b.y*h,Math.min(w,h)*.027f,p);p.setColor(Color.WHITE);p.setTextSize(15);c.drawText("BOT",b.x*w-15,b.y*h-25,p);}
   if(fire&&now%180<55&&bots.size()>0){Bot target=bots.get(0);shots.add(new Shot(target.x,target.y));fire=false;}
   Iterator<Shot> it=shots.iterator();while(it.hasNext()){Shot s=it.next();p.setColor(Color.CYAN);c.drawCircle(s.x*w,s.y*h,8,p);s.life--;if(s.life<=0){it.remove();if(!bots.isEmpty()){bots.remove(0);score+=100;if(bots.isEmpty())for(int i=0;i<5;i++)bots.add(new Bot(.1f+rnd.nextFloat()*.8f,.15f+rnd.nextFloat()*.65f));}}}
   p.setColor(Color.rgb(50,220,170));c.drawCircle(px*w,py*h,Math.min(w,h)*.025f,p);p.setColor(Color.WHITE);p.setTextSize(23);c.drawText("RAHGEER LASER WARS",24,34,p);p.setTextSize(17);c.drawText("SCORE "+score+"    HEALTH "+health+"    "+new String[]{"EASY","NORMAL","HARD"}[difficulty-1],24,60,p);
   p.setColor(Color.argb(130,255,255,255));c.drawCircle(w*.12f,h*.78f,Math.min(w,h)*.10f,p);c.drawCircle(w*.86f,h*.78f,Math.min(w,h)*.085f,p);p.setColor(Color.BLACK);p.setTextSize(20);c.drawText("MOVE",w*.12f-27,h*.78f+7,p);c.drawText("FIRE",w*.86f-20,h*.78f+7,p);
   p.setTextSize(14);c.setDrawFilter(null);c.drawText("Tap top-right to change difficulty",w-220,28,p);
   if(health<=0){p.setTextSize(42);c.drawText("PRACTICE OVER - TAP TO RESTART",w*.20f,h*.5f,p);}
   postInvalidateDelayed(33);
  }
  public boolean onTouchEvent(android.view.MotionEvent e){float x=e.getX()/getWidth(),y=e.getY()/getHeight();int a=e.getActionMasked();if(a==MotionEvent.ACTION_DOWN||a==MotionEvent.ACTION_MOVE){if(y<.13f&&x>.72f){if(a==MotionEvent.ACTION_DOWN)difficulty=difficulty%3+1;}else if(x<.28f&&y>.6f){moving=true;joyX=(x-.12f)*5;joyY=(y-.78f)*5;}else if(x>.72f&&y>.6f){if(a==MotionEvent.ACTION_DOWN)fire=true;}else if(health<=0)reset();}if(a==MotionEvent.ACTION_UP||a==MotionEvent.ACTION_CANCEL){moving=false;joyX=joyY=0;}return true;}
  class Bot{float x,y;Bot(float a,float b){x=a;y=b;}}
  class Shot{float x,y;int life=8;Shot(float a,float b){x=a;y=b;}}
 }
}
