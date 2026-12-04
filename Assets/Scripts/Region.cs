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
        public int DoorX => x + 2;
        public int DoorY => y + h - 1;
        public int ApproachY => y + h;
        public bool IsDoor(int px,int py) => target != null && px == DoorX && py == DoorY;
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
            foreach(var p in props) if(p.solid&&x>=p.x&&x<p.x+p.w&&y>=p.y&&y<p.y+p.h && !p.IsDoor(x,y)) return false;
            return true;
        }
    }
    public static class Region
    {
        public static readonly Dictionary<string,Area> Areas = Build();
        static Area New(Dictionary<string,Area> all,string id,string name,string sub,int art=0,int w=24,int h=24)
        {
            var a=new Area(id,name,sub,w,h);all.Add(id,a);
            Grove(a,0,0,w,2,art);Grove(a,0,h-2,w,2,art);
            Grove(a,0,2,2,h-4,art);Grove(a,w-2,2,2,h-4,art);
            return a;
        }
        static void Grove(Area a,int x,int y,int w,int h,int art=0)
        { for(int j=y;j<y+h;j+=2)for(int i=x;i<x+w;i+=2)a.Add(i,j,2,2,art); }
        static void Gate(Area a,int x,int y,string target,int tx,int ty)
        {
            a.props.RemoveAll(p=>x>=p.x&&x<p.x+p.w&&y>=p.y&&y<p.y+p.h);
            a.Rect(x,y,1,1,Ground.Path);a.exits.Add(new Exit(x,y,target,tx,ty));
        }
        static void Connect(Area a,int ax,int ay,Area b,int bx,int by,int adx,int ady,int bdx,int bdy)
        {Gate(a,ax,ay,b.id,bx+bdx,by+bdy);Gate(b,bx,by,a.id,ax+adx,ay+ady);}
        static void House(Dictionary<string,Area> all,Area town,int x,int y,int art,string name,string words,int npc=9)
        {
            var p=town.Add(x,y,4,4,art,true,name);
            string id=town.id+"-"+x+"-"+y;
            var room=new Area(id,name,town.name,10,10);all.Add(id,room);room.Rect(0,0,10,10,Ground.Floor);
            room.Rect(0,0,10,1,Ground.Wall);room.Rect(0,9,10,1,Ground.Wall);
            room.Rect(0,1,1,8,Ground.Wall);room.Rect(9,1,1,8,Ground.Wall);
            room.Add(1,1,2,2,11);room.Add(7,1,1,1,9);room.Add(7,5,1,1,9);
            room.Person(4,3,npc,words);p.target=id;p.tx=4;p.ty=7;
            town.Rect(p.DoorX,y+4,1,2,Ground.Path);
            room.Rect(4,9,1,1,Ground.Path);room.exits.Add(new Exit(4,9,town.id,p.DoorX,p.ApproachY));
        }
        static Dictionary<string,Area> Build()
        {
            var all=new Dictionary<string,Area>();
            var m=New(all,"mossbank","MOSSBANK","A little town of gardens and fresh starts");
            m.Rect(6,8,11,5,Ground.Path);m.Path(11,0,8,2);m.Path(8,2,8,9);m.Path(10,12,10,20);m.Path(4,19,19,19);
            House(all,m,10,4,4,"Your home","The road north winds through the orchard to Alderwick. Take your time, and come home whenever you like.");
            House(all,m,3,14,7,"Field study house","We are mapping the coast first. Creature research can wait.",15);
            House(all,m,17,14,5,"Mossbank rest house","HEAL:A little rest goes a long way. Your companions and supplies are restored.",13);
            House(all,m,3,3,4,"Gardener's cottage","I plant red flowers by the pond so travelers can find their way home.",8);
            m.Rect(17,8,5,4,Ground.Water);m.Add(8,8,1,1,8,true,"MOSSBANK / North: Orchard Way / M: region map");
            m.Add(16,7,1,1,9);m.Add(17,7,1,1,9);m.Add(16,8,1,1,9);m.Add(16,9,1,1,9);
            Grove(m,14,2,8,4);Grove(m,2,8,4,4);Grove(m,12,14,4,4);Grove(m,2,20,20,2);
            m.Add(4,12,3,1,12);m.Add(13,12,3,1,12);m.Person(8,11,8,"Our paths are pale, our gardens bright. Follow the northern gap in the trees.");m.Person(14,10,11,"Face a door and press Z to go inside.");

            var o=New(all,"orchard","ORCHARD WAY","Route 01 / orchards and a fishing pond",0,24,32);
            o.Path(11,31,11,26);o.Path(5,26,11,26);o.Path(5,15,5,26);o.Path(5,15,17,15);o.Path(17,7,17,15);o.Path(11,7,17,7);o.Path(11,0,11,7);
            Grove(o,2,2,8,10);Grove(o,14,2,8,4);Grove(o,8,18,4,6);Grove(o,2,28,8,2);Grove(o,14,28,8,2);
            o.Rect(15,20,7,7,Ground.Water);o.Rect(8,12,7,3,Ground.Grass);o.Rect(19,8,3,9,Ground.Grass);o.Rect(2,17,3,9,Ground.Grass);
            o.Person(14,23,12,"The orchard bends around this pond. Alderwick is north, Mossbank south.");o.Add(13,24,2,2,13,false);o.Add(7,25,1,1,8,true,"ORCHARD WAY / Follow the winding path north to Alderwick.");
            o.Add(13,8,1,1,9);o.Add(14,8,1,1,9);o.Person(16,13,8,"These trees make the best shade on a summer day.");

            var a=New(all,"alderwick","ALDERWICK","The market beneath the old trees");
            a.Rect(8,8,8,9,Ground.Path);a.Path(11,0,11,8);a.Path(11,16,11,23);a.Path(4,11,19,11);a.Path(4,20,19,20);
            House(all,a,3,5,6,"Seed & Sundry","We send seeds south and supplies north. Pinewatch starts beyond the northern trees.",10);
            House(all,a,17,5,5,"Alderwick rest house","HEAL:Welcome to Alderwick. Rest here before the ridge.",13);
            House(all,a,3,16,4,"Weaver's home","We weave Bellwater's sails here. Every town has a part to play.");
            House(all,a,17,16,7,"Wayfarers' guild","North to Flintvale, then east to Bellwater. Those are the old coast roads.",15);
            a.Add(10,10,2,2,10);a.Add(8,8,1,1,9);a.Add(15,8,1,1,9);a.Add(8,15,1,1,9);a.Add(15,15,1,1,9);
            Grove(a,2,2,8,2);Grove(a,14,2,8,2);Grove(a,2,12,6,2);Grove(a,16,12,6,2);
            a.Person(13,13,10,"The fountain is our meeting place. You will always find someone here.");a.Person(9,17,11,"Pinewatch's switchbacks start just north of town.");a.Add(13,20,1,1,8,true,"ALDERWICK / North: Pinewatch / South: Orchard Way");

            var p=New(all,"pinewatch","PINEWATCH TRAIL","Route 02 / woodland switchbacks",1,24,32);
            p.Path(11,31,11,27);p.Path(5,27,11,27);p.Path(5,17,5,27);p.Path(5,17,17,17);p.Path(17,8,17,17);p.Path(11,8,17,8);p.Path(11,0,11,8);
            Grove(p,2,2,8,12,1);Grove(p,14,2,8,4,1);Grove(p,8,20,14,6,1);Grove(p,8,11,8,4,1);Grove(p,20,8,2,12,1);Grove(p,14,28,8,2,1);
            p.Rect(2,18,3,9,Ground.Grass);p.Rect(8,15,8,2,Ground.Grass);p.Rect(14,6,6,2,Ground.Grass);
            p.Person(15,18,11,"The trail folds back on itself. Follow it uphill to Flintvale.");p.Add(7,25,1,1,8,true,"PINEWATCH / The northern switchback leads to Flintvale.");p.Add(19,6,2,2,2,true,"The ridge stone is warm in the afternoon sun.");

            var f=New(all,"flintvale","FLINTVALE","Stoneworkers at the foot of the ridge",2);
            f.Rect(2,2,20,20,Ground.Stone);f.Path(11,23,11,10);f.Path(4,10,23,10);f.Path(4,19,19,19);
            House(all,f,3,4,5,"Flintvale rest house","HEAL:Rest before the river crossing. The harbor is still a walk away.",13);
            House(all,f,15,3,7,"Stoneworkers' hall","Our quarry stone built the lighthouse. The coast road leaves east.",14);
            House(all,f,3,15,4,"Mason's cottage","A good wall lasts longer than the person who built it.",14);
            House(all,f,16,15,6,"Ridge provisions","Cross Riverwalk's bridge and keep east to Bellwater.",10);
            Grove(f,8,2,6,4,2);f.Add(8,8,2,2,10);f.Add(20,5,1,1,11);f.Add(20,6,1,1,11);Grove(f,8,14,2,4,2);Grove(f,13,14,2,4,2);
            f.Person(15,11,14,"The east road follows the river down to the sea.");f.Add(20,12,1,1,8,true,"FLINTVALE / East: Riverwalk / South: Pinewatch");

            var r=New(all,"riverwalk","RIVERWALK","Route 03 / a bridge over blue water",0,32,24);
            r.Rect(13,2,6,20,Ground.Water);r.Path(0,10,9,10);r.Path(9,6,9,10);r.Path(9,6,23,6);r.Path(23,6,23,10);r.Path(23,10,31,10);r.Rect(13,6,6,2,Ground.Bridge);
            Grove(r,2,2,6,6);Grove(r,20,2,10,2);Grove(r,2,14,6,8);Grove(r,26,14,4,8);
            r.Rect(9,13,3,7,Ground.Grass);r.Rect(20,13,5,6,Ground.Grass);r.Rect(25,5,5,4,Ground.Grass);
            r.Person(10,12,12,"The river runs straight to Bellwater. The bridge is north of me.");r.Person(21,8,11,"The sea air reaches even this far inland.");r.Add(25,11,1,1,8,true,"RIVERWALK / West: Flintvale / East: Bellwater");

            var b=New(all,"bellwater","BELLWATER","Bright roofs and harbor lights");
            b.Rect(17,2,5,20,Ground.Water);b.Rect(2,20,20,2,Ground.Water);b.Path(0,10,16,10);b.Path(9,5,9,19);b.Path(3,18,16,18);b.Rect(16,10,5,2,Ground.Bridge);b.Rect(14,19,6,2,Ground.Bridge);
            House(all,b,3,4,5,"Bellwater rest house","HEAL:You made it to the sea. Stay and rest a while.",13);
            House(all,b,12,4,6,"Harbor exchange","Sails from Alderwick, stone from Flintvale, seeds from Mossbank. All roads meet here.",10);
            House(all,b,3,13,4,"Sailor's home","When the wind picks up, you can hear the lighthouse bell.",12);
            b.Add(13,13,3,5,15,true,"Bellwater lighthouse watches over the river mouth.");b.Person(19,10,12,"No ships leave today. Enjoy the view before you head home.");b.Person(11,12,9,"This is the end of the coast road, but not the end of the world.");b.Add(7,9,1,1,8,true,"BELLWATER / West: Riverwalk and the inland towns");b.Add(16,13,1,1,11);b.Add(16,14,1,1,11);b.Add(11,7,1,1,9);b.Add(11,8,1,1,9);
            Connect(m,11,0,o,11,31,0,2,0,-2);Connect(o,11,0,a,11,23,0,2,0,-2);
            Connect(a,11,0,p,11,31,0,2,0,-2);Connect(p,11,0,f,11,23,0,2,0,-2);
            Connect(f,23,10,r,0,10,-2,0,2,0);Connect(r,31,10,b,0,10,-2,0,2,0);
            return all;
        }
    }
}
