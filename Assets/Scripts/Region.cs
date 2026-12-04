using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketWilds
{
    public enum Ground { Meadow, Path, Grass, Water, Stone, Bridge, Floor, Wall }
    public class Prop
    {
        public int x, y, w, h, art;
        public bool solid;
        public string words, target;
        public int tx, ty;
        public bool person;
        public Prop(int x, int y, int w, int h, int art, bool solid = true, string words = null)
        { this.x=x; this.y=y; this.w=w; this.h=h; this.art=art; this.solid=solid; this.words=words; }
    }
    public class Exit
    {
        public int x,y,tx,ty;
        public string target;
        public Exit(int x,int y,string target,int tx,int ty) { this.x=x;this.y=y;this.target=target;this.tx=tx;this.ty=ty; }
    }
    public class Area
    {
        public string id, name, subtitle;
        public int width, height;
        public Ground[,] tiles;
        public List<Prop> props = new List<Prop>();
        public List<Exit> exits = new List<Exit>();
        public Area(string id,string name,string subtitle,int width=40,int height=32)
        { this.id=id;this.name=name;this.subtitle=subtitle;this.width=width;this.height=height;tiles=new Ground[width,height]; }
        public void Rect(int x,int y,int w,int h,Ground tile)
        { for(int j=y;j<y+h;j++) for(int i=x;i<x+w;i++) if(i>=0&&j>=0&&i<width&&j<height) tiles[i,j]=tile; }
        public void Path(int x,int y,int ex,int ey,int width=2)
        { Rect(Math.Min(x,ex),y,Math.Abs(ex-x)+width,width,Ground.Path); Rect(ex,Math.Min(y,ey),width,Math.Abs(ey-y)+width,Ground.Path); }
        public Prop Add(int x,int y,int w,int h,int art,bool solid=true,string words=null)
        { var p=new Prop(x,y,w,h,art,solid,words);props.Add(p);return p; }
        public void Person(int x,int y,int art,string words) { var p=Add(x,y,1,1,art,true,words);p.person=true; }
        public bool Walkable(int x,int y)
        {
            if(x<0||y<0||x>=width||y>=height||(tiles[x,y]==Ground.Water||tiles[x,y]==Ground.Wall)) return false;
            foreach(var p in props) if(p.solid&&x>=p.x&&x<p.x+p.w&&y>=p.y&&y<p.y+p.h) return false;
            return true;
        }
    }
    public static class Region
    {
        public static readonly Dictionary<string,Area> Areas = Build();
        static Area New(Dictionary<string,Area> all,string id,string name,string sub,int borderArt=0)
        {
            var a=new Area(id,name,sub);all.Add(id,a);
            for(int x=0;x<40;x+=2) { a.Add(x,0,2,2,borderArt);a.Add(x,30,2,2,borderArt); }
            for(int y=2;y<30;y+=2) { a.Add(0,y,2,2,borderArt);a.Add(38,y,2,2,borderArt); }
            return a;
        }
        static void Gate(Area a,int x,int y,string target,int tx,int ty)
        {
            a.props.RemoveAll(p=>x>=p.x&&x<p.x+p.w&&y>=p.y&&y<p.y+p.h);
            a.Rect(x,y,1,1,Ground.Path);a.exits.Add(new Exit(x,y,target,tx,ty));
        }
        static void Connect(Area a,int ax,int ay,Area b,int bx,int by,int adx,int ady,int bdx,int bdy)
        { Gate(a,ax,ay,b.id,bx+bdx,by+bdy);Gate(b,bx,by,a.id,ax+adx,ay+ady); }
        static void House(Dictionary<string,Area> all,Area town,int x,int y,int art,string name,string dialogue,int npc=9)
        {
            var p=town.Add(x,y,4,4,art,true,name);
            string id=town.id+"-"+x+"-"+y;
            var room=new Area(id,name,town.name,16,14);all.Add(id,room);
            room.Rect(0,0,16,14,Ground.Floor);
            for(int i=0;i<16;i++) { room.Rect(i,0,1,1,Ground.Wall);room.Rect(i,13,1,1,Ground.Wall); }
            for(int j=1;j<13;j++) {room.Rect(0,j,1,1,Ground.Wall);room.Rect(15,j,1,1,Ground.Wall);}
            room.Add(2,2,2,2,9);room.Add(11,2,2,2,11);
            room.Add(4,4,2,1,12);room.Add(9,4,2,1,12);
            room.Person(7,4,npc,dialogue);
            room.Add(3,8,2,2,9);room.Add(11,8,2,2,9);
            p.target=id;p.tx=7;p.ty=11;
            town.Path(x+1,y+4,x+1,Math.Min(27,y+6));
            room.Rect(7,13,1,1,Ground.Path);
            room.exits.Add(new Exit(7,13,town.id,x+1,y+4));
        }
        static Dictionary<string,Area> Build()
        {
            var all=new Dictionary<string,Area>();
            var moss=New(all,"mossbank","MOSSBANK","Gardens at the beginning of the road");
            moss.Path(19,0,19,27);moss.Path(7,18,31,18);moss.Path(7,26,31,26);
            House(all,moss,5,11,4,"Your home","The road is yours. Visit Alderwick, Flintvale and Bellwater. Come home whenever you like.");
            House(all,moss,26,11,4,"Gardener's cottage","Flowers follow the sun. The northern path follows the old orchard.",8);
            House(all,moss,26,21,5,"Mossbank rest house","HEAL:Take a breath. Your companions are rested and your supplies are refilled.",13);
            House(all,moss,5,21,7,"Field study house","We are charting the region first. Creature research will come later.",15);
            moss.Add(7,5,3,4,14,true,"The Mossbank windmill turns above the seed gardens.");
            for(int y=4;y<=8;y+=2) {moss.Add(27,y,2,2,9);moss.Add(30,y,2,2,9);}
            moss.Add(22,18,1,1,8,true,"MOSSBANK / North: Orchard Way and Alderwick. M opens your region map.");
            moss.Person(16,21,8,"My sister sells seeds in Alderwick. Follow the winding orchard trail north.");
            moss.Person(11,18,9,"You can enter buildings by facing their front door and pressing Z.");

            var orchard=New(all,"orchard","ORCHARD WAY","Route 01 / hedgerows and a quiet pond");
            orchard.Path(19,31,19,25);orchard.Path(19,25,9,25);orchard.Path(9,12,9,25);orchard.Path(9,12,27,12);orchard.Path(27,5,27,12);orchard.Path(19,5,27,5);orchard.Path(19,0,19,5);
            orchard.Rect(24,18,10,8,Ground.Water);
            orchard.Rect(4,15,4,9,Ground.Grass);orchard.Rect(12,15,7,6,Ground.Grass);orchard.Rect(29,5,6,8,Ground.Grass);
            for(int x=4;x<18;x+=3) {orchard.Add(x,4,2,2,0);orchard.Add(x,8,2,2,0);}
            for(int y=15;y<27;y+=3) orchard.Add(35,y,2,2,0);
            orchard.Add(22,23,2,2,13,false);orchard.Person(22,22,12,"I fish here for the quiet. The orchard bends west, then east, before Alderwick.");
            orchard.Add(11,24,1,1,8,true,"ORCHARD WAY / South: Mossbank / North: Alderwick");
            orchard.Person(24,10,8,"Leave the flowers for the next traveler.");

            var alder=New(all,"alderwick","ALDERWICK","A market beneath the old trees");
            alder.Path(19,0,19,31);alder.Path(5,16,34,16);alder.Path(8,25,30,25);
            alder.Rect(15,11,10,10,Ground.Stone);alder.Add(18,13,3,3,10);
            House(all,alder,5,7,6,"Seed & Sundry","The market keeps the ridge supplied. North of town, follow Pinewatch's switchbacks.",10);
            House(all,alder,28,7,5,"Alderwick rest house","HEAL:Welcome, traveler. Your party is restored and capsules refilled.",13);
            House(all,alder,5,21,4,"Weaver's home","Bellwater sails are woven here and carried over the ridge.",9);
            House(all,alder,28,21,7,"Wayfarers' guild","Four towns share this road. Flintvale lies beyond Pinewatch; Bellwater is east of Flintvale.",15);
            alder.Path(6,12,6,16);alder.Path(29,12,29,16);
            alder.Person(16,19,10,"Market day or not, there is always someone by the fountain.");
            alder.Person(25,13,11,"Pinewatch is longer than Orchard Way. Look for the trail markers.");
            alder.Add(22,26,1,1,8,true,"ALDERWICK / North: Pinewatch Trail / South: Orchard Way");
            for(int x=4;x<=34;x+=6) alder.Add(x,3,2,2,0);

            var pine=New(all,"pinewatch","PINEWATCH TRAIL","Route 02 / forest switchbacks and ridge stones",1);
            pine.Path(19,31,19,26);pine.Path(7,26,19,26);pine.Path(7,17,7,26);pine.Path(7,17,29,17);pine.Path(29,8,29,17);pine.Path(19,8,29,8);pine.Path(19,0,19,8);
            for(int x=3;x<34;x+=3) if(x<17||x>21) {pine.Add(x,3,2,3,1);pine.Add(x,11,2,3,1);}
            for(int x=11;x<33;x+=3) pine.Add(x,22,2,2,2);
            pine.Rect(3,18,3,9,Ground.Grass);pine.Rect(23,4,10,3,Ground.Grass);pine.Rect(11,18,13,3,Ground.Grass);
            pine.Add(5,15,1,1,8,true,"PINEWATCH / Follow the switchback east, then north to Flintvale.");
            pine.Person(26,16,11,"The ridge shelters this forest. Flintvale's stoneworkers keep the trail clear.");
            pine.Add(32,7,3,3,2,true,"A weathered lookout stone. You can hear the river to the east.");

            var flint=New(all,"flintvale","FLINTVALE","A stone town at the foot of the ridge",2);
            flint.Rect(3,3,34,26,Ground.Stone);flint.Path(19,31,19,16);flint.Path(5,16,39,16);flint.Path(8,25,31,25);
            House(all,flint,5,8,5,"Flintvale rest house","HEAL:The ridge can be tiring. Rest here before crossing the river.",13);
            House(all,flint,26,7,7,"Stoneworkers' hall","Our stone built Bellwater's lighthouse. Take the eastern road and cross the long bridge.",14);
            House(all,flint,5,21,4,"Mason's cottage","Every wall has a story. Mine is mostly about keeping rain outside.",14);
            House(all,flint,28,21,6,"Ridge provisions","The Riverwalk bridges are open. East takes you all the way to the sea.",10);
            flint.Path(6,12,6,16);flint.Path(27,11,27,16);
            for(int x=5;x<23;x+=3) flint.Add(x,3,2,2,2);
            flint.Add(14,8,3,3,10,true,"A spring bubbles through a carved stone basin.");
            flint.Person(22,18,14,"Welcome to Flintvale. Our quarry is north of the square; the coast road leaves east.");
            flint.Add(34,18,1,1,8,true,"East: Riverwalk and Bellwater / South: Pinewatch and Alderwick");

            var river=New(all,"riverwalk","RIVERWALK","Route 03 / bridges, reed banks and river islands");
            river.Rect(15,2,7,28,Ground.Water);river.Rect(22,22,16,5,Ground.Water);
            river.Path(0,16,11,16);river.Path(11,9,11,16);river.Path(11,9,27,9);river.Path(27,9,27,16);river.Path(27,16,39,16);
            river.Rect(15,9,7,2,Ground.Bridge);
            river.Rect(4,5,5,7,Ground.Grass);river.Rect(29,4,6,7,Ground.Grass);river.Rect(25,18,9,3,Ground.Grass);
            river.Add(8,22,3,3,13,false);river.Path(11,17,11,24);
            river.Person(10,22,12,"The river runs to Bellwater. The main crossing is north of here.");
            river.Person(25,8,11,"Halfway across, stop and listen to the water.");
            river.Add(29,14,1,1,8,true,"RIVERWALK / West: Flintvale / East: Bellwater");
            for(int y=3;y<15;y+=3) river.Add(35,y,2,2,0);

            var bell=New(all,"bellwater","BELLWATER","Harbor lights at the end of the road");
            bell.Rect(26,2,12,28,Ground.Water);bell.Rect(2,27,36,3,Ground.Water);
            bell.Path(0,16,23,16);bell.Path(12,6,12,25);bell.Path(4,24,24,24);
            bell.Rect(24,15,10,3,Ground.Bridge);bell.Rect(22,24,8,3,Ground.Bridge);
            House(all,bell,4,7,5,"Bellwater rest house","HEAL:You made it to the harbor. Rest as long as you need.",13);
            House(all,bell,17,7,6,"Harbor exchange","Sailcloth from Alderwick, stone from Flintvale, seeds from Mossbank. All roads meet here.",10);
            House(all,bell,4,19,4,"Sailor's home","At dusk the lighthouse paints the water silver.",12);
            bell.Path(5,11,5,16);bell.Path(18,11,18,16);
            bell.Add(20,19,3,5,15,true,"Bellwater lighthouse. Its keeper watches over the river mouth.");
            bell.Person(30,16,12,"No ships leave today. For now, enjoy the view. The road home is always open.");
            bell.Person(15,18,9,"Four towns, three roads, and a whole region still waiting beyond them.");
            bell.Add(9,14,1,1,8,true,"BELLWATER / West: Riverwalk, Flintvale, and the inland towns");
            bell.Add(24,18,1,1,11);bell.Add(25,19,1,1,11);
            // Authored landscaping keeps roads open while giving the town blocks defined edges.
            foreach(int x in new[]{12,15,23}) {moss.Add(x,10,2,2,0);moss.Add(x,27,2,2,0);}
            moss.Add(13,14,2,2,9);moss.Add(23,14,2,2,9);moss.Add(13,22,2,2,9);moss.Add(23,22,2,2,9);
            moss.Add(10,9,4,1,12);moss.Add(25,9,5,1,12);
            moss.Add(3,17,2,2,0);moss.Add(33,17,2,2,0);
            alder.Add(11,11,2,2,0);alder.Add(26,11,2,2,0);alder.Add(11,20,2,2,9);alder.Add(25,20,2,2,9);
            alder.Add(14,8,2,2,9);alder.Add(23,8,2,2,9);alder.Add(11,27,2,2,0);alder.Add(25,27,2,2,0);
            flint.Add(11,13,2,2,2);flint.Add(31,12,2,2,2);flint.Add(13,22,2,2,2);flint.Add(24,22,2,2,2);
            flint.Add(23,10,1,1,11);flint.Add(24,11,1,1,11);
            bell.Add(9,10,2,2,9);bell.Add(15,10,2,2,9);bell.Add(15,21,2,2,0);bell.Add(23,11,2,2,9);
            bell.Add(18,24,1,1,11);bell.Add(19,25,1,1,11);
            // Forest thickets make the switchbacks read as a trail, not an open field.
            foreach(int x in new[]{10,13,16,22,25}) pine.Add(x,14,2,2,1);
            foreach(int x in new[]{10,13,16,22,25,28,31}) pine.Add(x,28,2,2,1);
            foreach(int y in new[]{5,8,11,20,23,26})pine.Add(34,y,2,3,1);
            orchard.Add(12,22,2,2,0);orchard.Add(15,22,2,2,0);orchard.Add(21,15,2,2,0);
            orchard.Add(4,26,2,2,9);orchard.Add(7,28,2,2,9);
            Connect(moss,19,0,orchard,19,31,0,2,0,-2);
            Connect(orchard,19,0,alder,19,31,0,2,0,-2);
            Connect(alder,19,0,pine,19,31,0,2,0,-2);
            Connect(pine,19,0,flint,19,31,0,2,0,-2);
            Connect(flint,39,16,river,0,16,-2,0,2,0);
            Connect(river,39,16,bell,0,16,-2,0,2,0);
            return all;
        }
    }
}
