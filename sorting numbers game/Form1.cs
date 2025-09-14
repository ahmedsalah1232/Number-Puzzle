using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sorting_numbers_game
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        List<Button> listbuttons = new List<Button>();
        int numx = 5;
        int numy = 5;
        int stepcount = 0;
        Button topbutton;
        Stopwatch clock = new Stopwatch();

        private void btnstart_Click(object sender, EventArgs e)
        {
            label3.Visible = true;
            label1.Visible = true;
            label2.Visible = false;
            label4.Visible = false;
            pictureBox1.Visible = false;
            clock.Start();
            timer1.Enabled = true;
            List<Button> listbutt = new List<Button>();
            int x = 1;
            int y = 1;
            int county = 0;
            for(int i=0;i<(numx*numy);i++)
            {
                AddButton(x, y, "button" + i, "");
                listbutt.Add(topbutton);
                listbuttons.Add(topbutton);
                county++;
                if(county==numx)
                {
                    county = 0;
                    x += 50;
                    y = 1;
                }
                else
                {
                    y += 50;
                }
            }
            Random random = new Random();
            int n=numx*numy-1;
            for(int i=0;i<n;i++)
            {
                int rn = random.Next(0, listbutt.Count);
                listbutt[rn].Text = i.ToString();
                listbutt.RemoveAt(rn);

            }
            for (int i = 0; i < listbutt.Count; i++)
            {
                listbutt[i].Text = " ";
                topbutton = listbutt[i];
            }
            btnstart.Visible = false;
            restart.Visible = true;
        }
        void youwin(List< Button > l)
        {
            bool flag = true;
            foreach(Button item in l)
            {
                if (item.Name != "button" + item.Text)
                {
                    flag = false;
                }

            }
            if(flag) 
            {
                MessageBox.Show("YOU WIN"); 
                clock.Stop();
            }

        }
        private void btn_click(object sender, EventArgs e)
        {
            Button click_move = (Button)sender;
            Button freebutton = null;
            string text = "";
            if(click_move.Name.Equals(topbutton.Name))
            {
                return;
            }
            if(click_move.Location.Y==topbutton.Location.Y)
            {
                List<Button> listb = getlist(0, click_move.Location.Y);
                foreach(Button item in listb)
                {
                    if(item.Location.X>=topbutton.Location.X&&item.Location.X<=click_move.Location.X)
                    {
                        if(freebutton==null)
                        {
                            freebutton = item;
                        }
                        else
                        {
                            freebutton.Text = item.Text;
                            freebutton = item;
                            item.Text= "";
                        }
                    }
                    else if(item.Location.X <= topbutton.Location.X && item.Location.X >= click_move.Location.X)
                    {
                        if(item.Name.Equals(click_move.Name))
                        {
                            text=click_move.Text;
                            click_move.Text = "";
                            freebutton = click_move;
                        }
                        else
                        {
                            string dd=item.Text;
                            item.Text = text;
                            text=dd;
                        }
                    }
                }
                topbutton = freebutton;
            }
            else if(click_move.Location.X == topbutton.Location.X)
            {
                List<Button> listb = getlist(click_move.Location.X, 0);
                foreach(Button item in listb)
                {
                    if(item.Location.Y >= topbutton.Location.Y && item.Location.Y <= click_move.Location.Y)
                    {
                        if(freebutton==null)
                        {
                            freebutton = item;
                        }
                        else
                        {
                            freebutton.Text = item.Text;
                            freebutton = item;
                            item.Text = "";
                        }
                    }
                    else if(item.Location.Y <= topbutton.Location.Y && item.Location.Y >= click_move.Location.Y)
                    {
                        if(item.Name.Equals(click_move.Name))
                        {
                            text=click_move.Text;
                            click_move.Text = "";
                            freebutton = click_move;
                        }
                        else
                        {
                            string dd = item.Text;
                            item.Text = text;
                            text = dd;
                        }
                    }
                }
                topbutton = freebutton;
            }
        }
        List<Button> getlist(int x,int y)
        {
            List<Button> list = new List<Button>();
            if(x>0)
            {
                foreach(Button item in listbuttons)
                {
                    if(item.Location.X==x)
                        list.Add(item);
                }
            }
            else if(y>0)
            {
                foreach (Button item in listbuttons)
                {
                    if (item.Location.Y == y)
                        list.Add(item);
                }
            }
            return list;
        }
        void AddButton(int x,int y,string name,string text)
        {
            topbutton = new Button();
            topbutton.Location = new Point(x, y);
            topbutton.Name = name;
            topbutton.Text = text;
            topbutton.Width = 50;
            topbutton.Height = 50;
            topbutton.BackColor = Color.Gold;
            topbutton.Click += new EventHandler(btn_click);
            Controls.Add(topbutton);
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label3.Text = string.Format("{0:hh\\:mm\\:ss\\:ff}", clock.Elapsed);
            youwin(listbuttons);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void restart_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
