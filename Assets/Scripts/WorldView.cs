using System;
using UnityEngine;

namespace PocketWilds
{
    public partial class PocketGame
    {
        Texture2D worldAtlas, peopleAtlas, motionAtlas;
        Vector2 walkFrom;
        float walkStart = -1;
        int facing;
        const float StepTime = .15f;
        Area Current => Region.Areas[state.area];
        Vector2 Position => Vector2.Lerp(walkFrom,new Vector2(state.x,state.y),Mathf.Clamp01((Time.unscaledTime-walkStart)/StepTime));
        void Awake()
        {
            Application.runInBackground=true;
            worldAtlas=Resources.Load<Texture2D>("Art/WorldFuture");
            peopleAtlas=Resources.Load<Texture2D>("Art/PeopleColor");
            motionAtlas=Resources.Load<Texture2D>("Art/EnvironmentMotion");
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
            TryStep(dx,dy);
        }
        bool TryStep(int dx,int dy)
        {
            facing=dx<0?2:dx>0?3:dy<0?1:0;
            foreach(var p in Current.props)
                if(p.IsDoor(state.x+dx,state.y+dy) && dy==-1 && state.y==p.ApproachY)
                { BeginDoor(p); return true; }
            if(!Current.Walkable(state.x+dx,state.y+dy)) return false;
            Rustle(state.x,state.y);
            walkFrom=new Vector2(state.x,state.y);walkStart=Time.unscaledTime;nextMove=walkStart+StepTime;
            state.x+=dx;state.y+=dy;Rustle(state.x,state.y);
            foreach(var exit in Current.exits)
                if(state.x==exit.x&&state.y==exit.y) {Travel(exit.target,exit.tx,exit.ty);break;}
            return true;
        }
        void Travel(string id,int x,int y) {state.area=id;state.x=x;state.y=y;enteredAt=Time.unscaledTime;rustles.Clear();ResetWalk();}
        void Interact()
        {
            int x=state.x+(facing==2?-1:facing==3?1:0),y=state.y+(facing==1?-1:facing==0?1:0);
            foreach(var p in Current.props)
            {
                if(x<p.x||x>=p.x+p.w||y<p.y||y>=p.y+p.h) continue;
                if(p.target!=null)
                {
                    if(state.y==p.ApproachY && state.x==p.DoorX && facing==1) BeginDoor(p);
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
        readonly System.Collections.Generic.Dictionary<string,Texture2D> nativeSprites = new System.Collections.Generic.Dictionary<string,Texture2D>();
        Texture2D[] terrain;
        float enteredAt = -10;
        static Color C(byte r,byte g,byte b) => new Color32(r,g,b,255);
        void World()
        {
            if(terrain==null) MakeTerrain();
            var area=Current;Vector2 pos=Position;
            float cx=Mathf.Round(Mathf.Clamp(pos.x*16-72,0,Mathf.Max(0,area.width*16-160)));
            float cy=Mathf.Round(Mathf.Clamp(pos.y*16-64,0,Mathf.Max(0,area.height*16-144)));
            var previous=GUI.matrix;GUI.matrix=previous*Matrix4x4.Scale(new Vector3(2,2,1));
            GUI.BeginGroup(new Rect(0,0,160,144));
            Fill(0,0,160,144,C(28,40,56));
            for(int y=0;y<area.height;y++)for(int x=0;x<area.width;x++)
            {
                float px=x*16-cx,py=y*16-cy;
                if(px < -16 || px>=160 || py < -16 || py>=144)continue;
                Ground tile=area.tiles[x,y];
                GUI.DrawTexture(new Rect(px,py,16,16),terrain[(int)tile]);
                if(tile==Ground.Grass) DrawGrass(x,y,px,py,false);
                if(tile==Ground.Water)
                {
                    int phase=EnvironmentAnimation.WaterFrame(Time.unscaledTime,x,y);
                    Fill(px+2+phase*2,py+4,3,1,C(111,155,176));Fill(px+9-phase,py+11,2,1,C(92,137,163));
                    if((x*3+y*7)%9==0) Motion(8+phase,new Rect(px,py,16,16));
                    // Rock banks follow the water boundary; bridge ends remain open.
                    if(y>0 && Shore(area.tiles[x,y-1])) Bank(px,py,16,3);
                    if(y+1<area.height && Shore(area.tiles[x,y+1])) Bank(px,py+13,16,3);
                    if(x>0 && Shore(area.tiles[x-1,y])) Bank(px,py,3,16);
                    if(x+1<area.width && Shore(area.tiles[x+1,y])) Bank(px+13,py,3,16);
                }
            }
            var props=new System.Collections.Generic.List<Prop>(area.props);
            props.Sort((a,b)=>(a.y+a.h).CompareTo(b.y+b.h));
            bool drawn=false;
            foreach(var p in props)
            {
                if(!drawn&&p.y+p.h>pos.y+1) {DrawPlayer(pos,cx,cy);drawn=true;}
                float px=p.x*16-cx,py=p.y*16-cy;
                if(px+p.w*16 < 0 || px>=160 || py+p.h*16 < 0 || py>160)continue;
                if(p.person) Atlas(peopleAtlas,p.art,new Rect(px,py-4,16,20));
                else if(p.art==0||p.art==1) DrawTree(p,px,py);
                else if(p.art==9) Motion(12+EnvironmentAnimation.WindFrame(Time.unscaledTime,p.x,p.y),new Rect(px,py,p.w*16,p.h*16));
                else Atlas(worldAtlas,p.art,new Rect(px,py,p.w*16,p.h*16));
                if(p.target!=null) DrawDoor(p,cx,cy);
                DrawPropMotion(p,px,py);
            }
            if(!drawn) DrawPlayer(pos,cx,cy);
            // Foreground leaves cover boots, while heads stay visible above the grass.
            for(int y=Mathf.Max(0,(int)(cy/16));y<Mathf.Min(area.height,(int)(cy/16)+10);y++)
                for(int x=Mathf.Max(0,(int)(cx/16));x<Mathf.Min(area.width,(int)(cx/16)+11);x++)
                    if(area.tiles[x,y]==Ground.Grass && y>=Mathf.CeilToInt(pos.y)) DrawGrass(x,y,x*16-cx,y*16-cy,true);
            if(transitionFade>0) Fill(0,0,160,144,new Color(0.06f,.08f,.13f,transitionFade));
            GUI.EndGroup();
            GUI.matrix=previous;
            if(Time.unscaledTime-enteredAt<1.8f && mode=="world")
            {Panel(6,6,Mathf.Min(300,Current.name.Length*8+20),24);Label(14,9,280,19,Current.name);}
        }
        bool Shore(Ground tile) => tile!=Ground.Water && tile!=Ground.Bridge;
        void Bank(float x,float y,int w,int h)
        {
            Fill(x,y,w,h,C(48,58,68));
            if(w>h)for(int i=0;i<w;i+=4)Fill(x+i,y+1,3,1,C(119,131,134));
            else for(int i=0;i<h;i+=4)Fill(x+1,y+i,1,3,C(119,131,134));
        }
        void MakeTerrain()
        {
            terrain=new Texture2D[9];
            for(int t=0;t<terrain.Length;t++)
            {
                var tile=(Ground)t;var tex=new Texture2D(16,16,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                Color ground=tile==Ground.Path?C(142,159,156):tile==Ground.Water?C(45,72,107):tile==Ground.Stone?C(125,135,153):tile==Ground.Floor?C(145,139,142):tile==Ground.Wall?C(70,78,104):tile==Ground.Bridge?C(79,96,113):C(78,124,105);
                for(int y=0;y<16;y++)for(int x=0;x<16;x++)tex.SetPixel(x,y,ground);
                for(int i=0;i<14;i++)
                {
                    int x=(i*7+3)%16,y=(i*11+i/3)%16;
                    if(tile==Ground.Meadow||tile==Ground.Grass)
                    {tex.SetPixel(x,y,C(55,101,85));tex.SetPixel((x+1)%16,(y+1)%16,C(110,151,121));}
                    if(tile==Ground.Path) {tex.SetPixel(x,y,C(109,130,128)); if(i%3==0)tex.SetPixel(x,(y+1)%16,C(169,179,166));}
                }
                if(tile==Ground.Stone||tile==Ground.Floor)
                    for(int x=0;x<16;x++){tex.SetPixel(x,0,C(97,108,126));if(x%8==0)for(int y=0;y<16;y++)tex.SetPixel(x,y,C(129,138,151));}
                if(tile==Ground.Bridge)
                    for(int y=0;y<16;y++)for(int x=0;x<16;x++)if(y%4==0)tex.SetPixel(x,y,C(43,56,76));else if(y%4==1)tex.SetPixel(x,y,C(129,149,157));
                if(tile==Ground.Wall)
                    for(int x=0;x<16;x++){tex.SetPixel(x,0,C(56,48,74));tex.SetPixel(x,14,C(151,159,175));}
                tex.Apply();terrain[t]=tex;
            }
        }
        void DrawPlayer(Vector2 pos,float cx,float cy)
        {
            float step=(Time.unscaledTime-walkStart)/StepTime;
            int frame=step>.15f && step<.85f ? 4 : 0;
            Atlas(peopleAtlas,facing+frame,new Rect(Mathf.Round(pos.x*16-cx),Mathf.Round(pos.y*16-cy)-4,16,20));
        }
        void Atlas(Texture2D texture,int index,Rect destination)
        {
            if(texture==null)return;
            GUI.DrawTexture(destination,NativeSprite(texture,index));
        }
        Texture2D NativeSprite(Texture2D texture,int index)
        {
            string key=texture.name+index;
            if(!nativeSprites.TryGetValue(key,out var sprite))
            {
                // Slice the sheet into native-size textures before display scaling.
                // Texture sampling, rather than high-resolution GUI drawing, keeps every visible pixel crisp.
                int cellW=texture.width/4,cellH=texture.height/4;
                int ox=index%4*cellW,oy=(3-index/4)*cellH;
                int minX=cellW,minY=cellH,maxX=0,maxY=0;
                for(int y=0;y<cellH;y++)for(int x=0;x<cellW;x++)
                    if(texture.GetPixel(ox+x,oy+y).a>.5f){minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);}
                bool human=texture.name.Contains("People");
                bool building=index>=4&&index<=7;
                int w=human?16:building?64:32,h=human?20:building?64:32;
                sprite=new Texture2D(w,h,TextureFormat.RGBA32,false){filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
                for(int y=0;y<h;y++)for(int x=0;x<w;x++)
                {
                    var color=texture.GetPixel(ox+minX+Mathf.Min(maxX-minX,(int)((x+.5f)*(maxX-minX+1)/w)),oy+minY+Mathf.Min(maxY-minY,(int)((y+.5f)*(maxY-minY+1)/h)));
                    color.a=color.a>.5f?1:0;sprite.SetPixel(x,y,color);
                }
                sprite.Apply();nativeSprites.Add(key,sprite);
            }
            return sprite;
        }
        void OnDestroy()
        {
            foreach(var texture in nativeSprites.Values)Destroy(texture);
            if(terrain!=null)foreach(var texture in terrain)Destroy(texture);
            if(motionFrames!=null)foreach(var texture in motionFrames)Destroy(texture);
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
