using System;
using UnityEngine;

namespace PocketWilds
{
    public partial class PocketGame
    {
        Texture2D worldAtlas, peopleAtlas;
        Vector2 walkFrom;
        float walkStart = -1;
        int facing;
        const float StepTime = .15f;
        Area Current => Region.Areas[state.area];
        Vector2 Position => Vector2.Lerp(walkFrom,new Vector2(state.x,state.y),Mathf.Clamp01((Time.unscaledTime-walkStart)/StepTime));
        void Awake()
        {
            Application.runInBackground=true;
            worldAtlas=Resources.Load<Texture2D>("Art/WorldAtlas");
            peopleAtlas=Resources.Load<Texture2D>("Art/PeopleAtlas");
            ResetWalk();
        }
        void ResetWalk() { walkFrom=new Vector2(state.x,state.y);walkStart=-1;nextMove=Time.unscaledTime+.2f; }
        void Update()
        {
            if(mode!="world") return;
            if(Input.GetKeyDown(KeyCode.Escape)) {mode="menu";return;}
            if(Input.GetKeyDown(KeyCode.M)) {mode="region";return;}
            if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)) {Interact();return;}
            if(Time.unscaledTime<nextMove) return;
            int dx=0,dy=0;
            if(Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A)) dx=-1;
            else if(Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D)) dx=1;
            else if(Input.GetKey(KeyCode.UpArrow)||Input.GetKey(KeyCode.W)) dy=-1;
            else if(Input.GetKey(KeyCode.DownArrow)||Input.GetKey(KeyCode.S)) dy=1;
            if(dx==0&&dy==0) return;
            facing=dx<0?2:dx>0?3:dy<0?1:0;
            if(!Current.Walkable(state.x+dx,state.y+dy)) return;
            walkFrom=new Vector2(state.x,state.y);walkStart=Time.unscaledTime;nextMove=walkStart+StepTime;
            state.x+=dx;state.y+=dy;
            foreach(var exit in Current.exits)
                if(state.x==exit.x&&state.y==exit.y) {Travel(exit.target,exit.tx,exit.ty);break;}
        }
        void Travel(string id,int x,int y) {state.area=id;state.x=x;state.y=y;ResetWalk();}
        void Interact()
        {
            int x=state.x+(facing==2?-1:facing==3?1:0),y=state.y+(facing==1?-1:facing==0?1:0);
            foreach(var p in Current.props)
            {
                if(x<p.x||x>=p.x+p.w||y<p.y||y>=p.y+p.h) continue;
                if(p.target!=null)
                {
                    if(state.y==p.y+p.h && (state.x==p.x+1||state.x==p.x+2)) Travel(p.target,p.tx,p.ty);
                    else Say(p.words+". The entrance is at the front.");
                    return;
                }
                if(p.words==null) return;
                if(p.words.StartsWith("HEAL:"))
                {foreach(var c in state.party)c.hp=c.MaxHp;state.capsules=Mathf.Max(10,state.capsules);Say(p.words.Substring(5));}
                else Say(p.words);
                return;
            }
        }
        void World()
        {
            var area=Current;
            Vector2 pos=Position;
            float cx=Mathf.Clamp(pos.x*16-152,0,Mathf.Max(0,area.width*16-320));
            float cy=Mathf.Clamp(pos.y*16-104,0,Mathf.Max(0,area.height*16-224));
            GUI.BeginGroup(new Rect(0,24,320,224));
            Fill(0,0,320,224,new Color32(224,239,177,255));
            for(int y=0;y<area.height;y++)for(int x=0;x<area.width;x++)
            {
                float px=Mathf.Round(x*16-cx),py=Mathf.Round(y*16-cy);
                if(px < -16 || px>320 || py < -16 || py>224)continue;
                Ground tile=area.tiles[x,y];
                Color shade=tile==Ground.Water?new Color32(71,102,74,255):tile==Ground.Path?new Color32(205,216,151,255):tile==Ground.Stone?new Color32(169,188,137,255):tile==Ground.Floor?new Color32(205,216,151,255):new Color32(224,239,177,255);
                Fill(px,py,16,16,shade);
                if(tile==Ground.Wall) {Fill(px,py,16,16,dark);Fill(px+1,py+3,14,9,mid);Fill(px+1,py+13,14,2,ink);}
                else if(tile==Ground.Water)
                {float shift=(int)(Time.unscaledTime*2)%2;Fill(px+3+shift,py+5,7,1,mid);Fill(px+8-shift,py+11,5,1,light);}
                else if(tile==Ground.Bridge) { Fill(px,py,16,16,dark);for(int i=1;i<16;i+=4) Fill(px+1,py+i,14,3,light); }
                else if(tile==Ground.Grass) Atlas(worldAtlas,3,new Rect(px,py,16,16));
                else if(tile==Ground.Stone||tile==Ground.Floor) {Fill(px,py+15,16,1,mid);Fill(px+15,py,1,16,mid);}
                else if(tile==Ground.Meadow && (x*7+y*3)%9==0) {Fill(px+4,py+7,1,2,mid);Fill(px+7,py+10,2,1,mid);}
                else if(tile==Ground.Path && (x+y)%3==0) {Fill(px+5,py+9,1,1,dark);Fill(px+11,py+4,1,1,mid);}
            }
            // Sort tall objects and people by their feet, so foreground canopies occlude the player.
            var props=new System.Collections.Generic.List<Prop>(area.props);
            props.Sort((a,b)=>(a.y+a.h).CompareTo(b.y+b.h));
            bool drawn=false;
            foreach(var p in props)
            {
                if(!drawn&&p.y+p.h>pos.y+1) {DrawPlayer(pos,cx,cy);drawn=true;}
                float px=Mathf.Round(p.x*16-cx),py=Mathf.Round(p.y*16-cy);
                if(p.person) Atlas(peopleAtlas,p.art,new Rect(px-4,py-12,24,28));
                else Atlas(worldAtlas,p.art,new Rect(px,py,p.w*16,p.h*16));
            }
            if(!drawn) DrawPlayer(pos,cx,cy);
            GUI.EndGroup();
            Fill(0,0,320,24,light);Label(8,3,245,20,area.name);
            if(Btn(272,2,42,20,"MAP"))mode="region";
            Fill(0,248,320,40,light);Fill(0,248,320,1,ink);
            Label(8,251,308,17,area.subtitle);
            Label(8,269,308,18,"WASD / arrows: walk   Z: talk / enter   M: map   Esc: menu");
        }
        void DrawPlayer(Vector2 pos,float cx,float cy)
        {
            int frame=(Time.unscaledTime-walkStart<StepTime && (state.x+state.y)%2==0)?4:0;
            Atlas(peopleAtlas,facing+frame,new Rect(Mathf.Round(pos.x*16-cx)-4,Mathf.Round(pos.y*16-cy)-12,24,28));
        }
        void Atlas(Texture2D texture,int index,Rect destination)
        {
            if(texture==null)return;
            GUI.DrawTextureWithTexCoords(destination,texture,new Rect((index%4)*.25f,1-(index/4+1)*.25f,.25f,.25f));
        }
        void RegionMap()
        {
            Panel(8,28,304,216);
            Label(20,36,280,24,"THE ALDER COAST",heading);
            Label(20,61,280,20,"Four towns • three roads • one journey");
            Fill(65,100,2,110,dark);Fill(65,100,192,2,dark);
            string[] ids={"mossbank","alderwick","flintvale","bellwater"};
            int[] xs={65,65,65,250},ys={210,158,100,100};
            for(int i=0;i<4;i++)
            {
                bool here=state.area.StartsWith(ids[i]);
                Fill(xs[i]-4,ys[i]-4,10,10,here?ink:dark);
                Label(i==3?225:xs[i]+9,i==3?112:i==2?ys[i]-20:ys[i]-8,i==3?75:130,22,i==3?"Bellwater":i==2?"Flintvale":i==1?"Alderwick":"Mossbank");
            }
            Label(77,181,160,20,"01 · Orchard Way");
            Label(77,127,170,20,"02 · Pinewatch Trail");
            Label(134,82,115,20,"03 · Riverwalk");
            Label(20,221,280,18,"You are in: "+Current.name);
            if(Btn(88,250,144,25,"Return to adventure"))mode="world";
            if(Event.current.type==EventType.KeyDown&&(Event.current.keyCode==KeyCode.M||Event.current.keyCode==KeyCode.Escape||Event.current.keyCode==KeyCode.Z)) {mode="world";Event.current.Use();}
        }
    }
}
