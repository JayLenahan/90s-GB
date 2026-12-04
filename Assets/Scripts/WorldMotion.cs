using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PocketWilds
{
    public partial class PocketGame
    {
        readonly Dictionary<Vector2Int,float> rustles=new Dictionary<Vector2Int,float>();
        Texture2D[] motionFrames;
        Prop openingDoor;
        float doorStarted,transitionFade;

        void Rustle(int x,int y)
        {
            if(x>=0&&y>=0&&x<Current.width&&y<Current.height&&Current.tiles[x,y]==Ground.Grass)
                rustles[new Vector2Int(x,y)]=Time.unscaledTime;
        }
        int GrassFrame(int x,int y)
        {
            float at=rustles.TryGetValue(new Vector2Int(x,y),out float value)?value:-100;
            return EnvironmentAnimation.GrassFrame(Time.unscaledTime,x,y,at);
        }
        void DrawGrass(int x,int y,float px,float py,bool foreground)
        {
            int frame=GrassFrame(x,y);
            if(!foreground) Motion(frame,new Rect(px,py,16,16));
            else
            {
                // Only the front leaves are redrawn; this never covers the player's head.
                GUI.BeginGroup(new Rect(px,py+9,16,7));
                Motion(frame,new Rect(0,-9,16,16));
                GUI.EndGroup();
            }
        }
        void Motion(int frame,Rect rect)
        {
            if(motionFrames==null) MakeMotionFrames();
            GUI.DrawTexture(rect,motionFrames[frame]);
        }
        void MakeMotionFrames()
        {
            motionFrames=new Texture2D[16];
            int cw=motionAtlas.width/4,ch=motionAtlas.height/4;
            for(int row=0;row<4;row++)
            {
                // Shared frame bounds are essential: individually trimmed frames would wobble and resize.
                int minX=cw,minY=ch,maxX=0,maxY=0;
                for(int col=0;col<4;col++)for(int y=0;y<ch;y++)for(int x=0;x<cw;x++)
                    if(motionAtlas.GetPixel(col*cw+x,(3-row)*ch+y).a>.6f)
                    {minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);}
                for(int col=0;col<4;col++)
                {
                    var tex=new Texture2D(16,16,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                    for(int y=0;y<16;y++)for(int x=0;x<16;x++)
                    {
                        int sx=minX+Mathf.Min(maxX-minX,(int)((x+.5f)*(maxX-minX+1)/16));
                        int sy=minY+Mathf.Min(maxY-minY,(int)((y+.5f)*(maxY-minY+1)/16));
                        var color=motionAtlas.GetPixel(col*cw+sx,(3-row)*ch+sy);color.a=color.a>.6f?1:0;tex.SetPixel(x,y,color);
                    }
                    tex.Apply();motionFrames[row*4+col]=tex;
                }
            }
        }
        void DrawTree(Prop p,float x,float y)
        {
            var sprite=NativeSprite(worldAtlas,p.art);
            int shift=EnvironmentAnimation.WindFrame(Time.unscaledTime*.5f,p.x,p.y)==1?1:0;
            float w=p.w*16+4,h=p.h*16+4;
            // The trunk stays fixed. Only the upper canopy changes by one pixel.
            GUI.DrawTextureWithTexCoords(new Rect(x-2+shift,y-4,w,h*.75f),sprite,new Rect(0,.25f,1,.75f));
            GUI.DrawTextureWithTexCoords(new Rect(x-2,y-4+h*.75f,w,h*.25f),sprite,new Rect(0,0,1,.25f));
        }
        void DrawPropMotion(Prop p,float x,float y)
        {
            int frame=EnvironmentAnimation.WaterFrame(Time.unscaledTime,p.x,p.y);
            if(p.person)return;
            if(p.art==8)
            {
                Fill(x+3,y+3+frame,10,1,new Color(.4f,.85f,.9f,.6f));
                Fill(x+6,y+13,3,1,frame<2?C(101,198,201):C(62,132,151));
            }
            if(p.art==10)
                Motion(8+frame,new Rect(x+p.w*4,y+p.h*7,p.w*8,p.h*5));
            if(p.art==15)
            {
                float bx=x+p.w*8,by=y+12;
                Fill(bx-3+frame,by,3,3,C(144,225,224));
                Fill(bx-5,by+4,10,1,new Color(.4f,.8f,.85f,frame%2==0?.4f:.15f));
            }
            if(p.target!=null)
            {
                int blink=(int)(Time.unscaledTime*.5f+p.x)%4;
                Fill(x+p.w*16-8,y+8,2,2,blink==0?C(223,161,97):C(58,108,120));
            }
        }
        void DrawDoor(Prop p,float cx,float cy)
        {
            // This rectangle and the movement threshold use the same single grid cell.
            float x=p.DoorX*16-cx,y=p.DoorY*16-cy;
            float open=openingDoor==p?Mathf.Clamp01((Time.unscaledTime-doorStarted)/.4f):0;
            Fill(x,y,16,16,C(24,33,49));
            Fill(x,y,16,2,C(101,198,201));
            Fill(x,y+2,1,14,C(122,147,158));Fill(x+15,y+2,1,14,C(122,147,158));
            int panel=(int)Mathf.Round(7*(1-open));
            Fill(x+1,y+2,panel,13,C(77,105,128));Fill(x+15-panel,y+2,panel,13,C(88,117,138));
            if(panel>0){Fill(x+panel,y+4,1,8,C(132,182,190));Fill(x+15-panel,y+4,1,8,C(132,182,190));}
            Fill(x,y+15,16,1,C(124,156,162));
            Fill(x+2,y+16,12,2,C(69,95,113));
        }
        void BeginDoor(Prop door)
        {
            if(mode!="world"||openingDoor!=null)return;
            StartCoroutine(EnterDoor(door));
        }
        IEnumerator EnterDoor(Prop door)
        {
            mode="transition";openingDoor=door;doorStarted=Time.unscaledTime;
            yield return new WaitForSeconds(.42f);
            walkFrom=new Vector2(state.x,state.y);state.x=door.DoorX;state.y=door.DoorY;walkStart=Time.unscaledTime;
            yield return new WaitForSeconds(StepTime+.04f);
            for(int i=1;i<=4;i++){transitionFade=i/4f;yield return new WaitForSeconds(.025f);}
            Travel(door.target,door.tx,door.ty);openingDoor=null;
            for(int i=3;i>=0;i--){transitionFade=i/4f;yield return new WaitForSeconds(.025f);}
            mode="world";nextMove=Time.unscaledTime+.15f;
        }
    }
}
