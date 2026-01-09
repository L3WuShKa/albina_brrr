using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK;
using OpenTK.Graphics.OpenGL;
using OpenTK.Input;

namespace albina_brrr
{
    class Prog : GameWindow
    {

        float car_poz = 0.0f;//deplasarea masinii pe ox
        float albina_orbita = 0.0f; // unghi rotatie albina ( si corpul si saripile toate 3)
        float rotatie_aripi = 0.0f; // rotatie aripi

        public Prog() : base(800, 600)
        {
            this.Title = "Albina Brrr";
            VSync = VSyncMode.On;
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.ClearColor(0.2f, 0.3f, 0.3f, 1.0f); // culoarea FUNDAL
            GL.Enable(EnableCap.DepthTest); //practic setez workspacel ul pt 3d

            //setarile de iuminare pt carcasa masina
            GL.Enable(EnableCap.Lighting); // pt calculele cu vectori
            GL.Enable(EnableCap.Light0); // activare O SURSA DE LUMINA
            GL.Enable(EnableCap.ColorMaterial);

            //pozitie lumina in spatiu:
            float[] pozitieLumina = { 1.0f, 1.0f, 1.0f, 0.0f }; //x,y,z,w
            GL.Light(LightName.Light0, LightParameter.Position, pozitieLumina);

            //setez si camera:
            Matrix4 p = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, Width / (float)Height, 1.0f, 100.0f);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref p);
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            if (Keyboard.GetState().IsKeyDown(Key.Escape))
            {
                this.Exit();
            }

            //animatia practic
            car_poz += 0.05f;
            if (car_poz > 20.0f)
            {
                //resetez, ca su mearga la infinit
                car_poz = -20.0f;
                // ***fix : nu trebuie resetate unghiurile albinei doar pozitia masinii
            }

            // ***fix : am scos incrementarea unghiurilor din if ca sa se invarta continuu
            albina_orbita += 2.0f;
            rotatie_aripi += 15.0f;

        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
            //setez camera
            // ***fix : am mutat camera mai in spate si mai sus sa se vada toata scena
            Matrix4 camera = Matrix4.LookAt(new Vector3(30, 25, 40), Vector3.Zero, Vector3.UnitY);
            GL.MatrixMode(MatrixMode.Modelview);
            GL.LoadMatrix(ref camera);
            DeseneazaAxele();
            //desenez scena
            GL.PushMatrix();
            //mut masina pe ox;
            GL.Translate(car_poz, 0.0f, 0.0f);
            DeseneazaRotile();
            DeseneazaCaroserieOpaca(); //ca sa am reflexie pe carcasa
            DeseneazaAlbina();
            DeseneazaCabinaTransparenta();
            //GL.Translate(0.0f, car_poz, 0.0f);
            GL.PopMatrix();
            SwapBuffers();
        }

        void DeseneazaRotile()
        {
            Vector3[] pozitii =
            {
                new Vector3(-2,1,-2.01f),
                new Vector3(-2,1,2.01f), // ***fix : am corectat duplicatul la coordonate
                new Vector3(2,1,2.01f),
                new Vector3(2,1,-2.01f), // ***fix : am corectat simetria rotilor
            };

            foreach (var pos in pozitii)
            {
                GL.PushMatrix();
                GL.Translate(pos);
                DeseneazaCerc(1.0f);
                GL.PopMatrix();
            }
        }

        void DeseneazaCaroserieOpaca()
        {
            //fac materialul lucios pt specular
            float[] reflexieAlba = { 1.0f, 1.0f, 1.0f, 1.0f };
            float[] gradLuciu = { 50.0f };

            GL.Material(MaterialFace.Front, MaterialParameter.Specular, reflexieAlba);
            GL.Material(MaterialFace.Front, MaterialParameter.Shininess, gradLuciu);

            GL.Color3(Color.Blue); //albastruu
            GL.PushMatrix();
            GL.Translate(0.0f, 2.5f, 0.0f); // ***fix : am pus translate inainte de scale e mai sigur
            GL.Scale(6.0f, 1.5f, 4.0f);
            DeseneazaCub();
            GL.PopMatrix();

            //scot luciul de pe alte obiecte
            float[] faraLuciu = { 0.0f, 0.0f, 0.0f, 1.0f };
            GL.Material(MaterialFace.Front, MaterialParameter.Specular, faraLuciu);

        }

        void DeseneazaAlbina()
        {
            GL.PushMatrix();
            // ***fix : am ridicat albina pe oy sa fie vizibila in interiorul cabinei
            GL.Translate(0.0f, 4.0f, 0.0f);
            GL.Rotate(albina_orbita, 0.0f, 1.0f, 0.0f); //rotatie albina in jurul masinii
            GL.Translate(1.5f, 0.0f, 0.0f); //ridic albina deasupra masinii
            //corpul albinii
            GL.Color3(Color.Yellow);
            GL.PushMatrix();
            GL.Scale(0.8f, 0.4f, 0.4f);
            DeseneazaCub();
            GL.PopMatrix();
            //aripile
            GL.Color3(Color.White);
            GL.PushMatrix();
            GL.Translate(0.0f, 0.2f, 0.2f);
            GL.Rotate(rotatie_aripi, 0.0f, 1.0f, 0.0f); //rotatie aripi
            DeseneazaTriunghi();
            GL.PopMatrix();
            GL.PushMatrix();
            GL.Translate(0.0f, 0.2f, -0.2f);
            GL.Rotate(-rotatie_aripi, 0.0f, 1.0f, 0.0f); //rotatie aripi
            // ***fix : am scos scale-ul dubios de la a doua aripa ca arata diferit
            DeseneazaTriunghi();
            GL.PopMatrix();
            GL.PopMatrix();
        }

        void DeseneazaCabinaTransparenta()
        {
            //transparenta se face ultima!!!1
            GL.Enable(EnableCap.Blend);
            GL.BlendFunc(BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha);
            GL.DepthMask(false); //dezactivez scrierea in depth buffer
            GL.Color4(0.8f, 0.9f, 1.0f, 0.4f); //cyan transparent
            GL.PushMatrix();
            // ***fix : am ridicat cabina mai sus pe axa y ca era ingropata in sasiu
            GL.Translate(0.0f, 4.0f, 0.0f);
            GL.Scale(4.0f, 2.5f, 3.5f);
            DeseneazaCub();
            GL.PopMatrix();
            GL.Disable(EnableCap.Blend);
            GL.DepthMask(true); // ***fix : e bine sa reactivezi depth mask
        }

        void DeseneazaCub()
        {
            GL.Begin(PrimitiveType.Quads);
            //fata
            GL.Normal3(0.0f, 0.0f, 1.0f);
            GL.Vertex3(-0.5f, -0.5f, 0.5f);
            GL.Vertex3(0.5f, -0.5f, 0.5f);
            GL.Vertex3(0.5f, 0.5f, 0.5f);
            GL.Vertex3(-0.5f, 0.5f, 0.5f);
            //spate
            GL.Normal3(0.0f, 0.0f, -1.0f);
            GL.Vertex3(-0.5f, -0.5f, -0.5f);
            GL.Vertex3(-0.5f, 0.5f, -0.5f);
            GL.Vertex3(0.5f, 0.5f, -0.5f);
            GL.Vertex3(0.5f, -0.5f, -0.5f);
            //stanga
            GL.Normal3(-1.0f, 0.0f, 0.0f);
            GL.Vertex3(-0.5f, -0.5f, -0.5f);
            GL.Vertex3(-0.5f, -0.5f, 0.5f);
            GL.Vertex3(-0.5f, 0.5f, 0.5f);
            GL.Vertex3(-0.5f, 0.5f, -0.5f);
            //dreapta
            GL.Normal3(1.0f, 0.0f, 0.0f);
            GL.Vertex3(0.5f, -0.5f, -0.5f);
            GL.Vertex3(0.5f, 0.5f, -0.5f);
            GL.Vertex3(0.5f, 0.5f, 0.5f);
            GL.Vertex3(0.5f, -0.5f, 0.5f);
            //sus
            GL.Normal3(0.0f, 1.0f, 0.0f);
            GL.Vertex3(-0.5f, 0.5f, -0.5f);
            GL.Vertex3(-0.5f, 0.5f, 0.5f);
            GL.Vertex3(0.5f, 0.5f, 0.5f);
            GL.Vertex3(0.5f, 0.5f, -0.5f);
            //jos
            GL.Normal3(0.0f, -1.0f, 0.0f);
            GL.Vertex3(-0.5f, -0.5f, -0.5f);
            GL.Vertex3(0.5f, -0.5f, -0.5f);
            GL.Vertex3(0.5f, -0.5f, 0.5f);
            GL.Vertex3(-0.5f, -0.5f, 0.5f);
            GL.End();
        }

        void DeseneazaCerc(float raza)
        {
            GL.Begin(PrimitiveType.TriangleFan);
            GL.Normal3(0.0f, 0.0f, 1.0f); //normala inspre camera
            GL.Vertex3(0.0f, 0.0f, 0.0f);
            for (int i = 0; i <= 30; i++)
            {
                double angle = 2.0 * Math.PI * i / 30;
                GL.Vertex3(raza * Math.Cos(angle), raza * Math.Sin(angle), 0.0f);
            }
            GL.End();
        }

        void DeseneazaTriunghi()
        {
            GL.Begin(PrimitiveType.Triangles);
            GL.Normal3(0.0f, 1.0f, 0.0f);
            // ***fix : am modificat coordonatele sa fie un triunghi real nu o linie
            GL.Vertex3(-0.5f, 0.0f, -0.3f);
            GL.Vertex3(0.5f, 0.0f, -0.3f);
            GL.Vertex3(0.0f, 0.0f, 0.5f);
            GL.End();
        }

        void DeseneazaAxele()
        {

            GL.Disable(EnableCap.Lighting); // ca sa nu fie afectate de lumina
            GL.LineWidth(2.5f);
            GL.Begin(PrimitiveType.Lines);
            //axa x - rosie
            GL.Color3(Color.Red);
            // ***fix : am corectat coordonatele axei x ca era desenata gresit
            GL.Vertex3(-50.0f, 0.0f, 0.0f);
            GL.Vertex3(50.0f, 0.0f, 0.0f);
            //axa y - verde
            GL.Color3(Color.Green);
            GL.Vertex3(0.0f, 0.0f, 0.0f);
            GL.Vertex3(0.0f, 50.0f, 0.0f);
            //axa z - albastra
            GL.Color3(Color.Blue);
            GL.Vertex3(0.0f, 0.0f, -50.0f); // ***fix : am lungit axa z in ambele sensuri
            GL.Vertex3(0.0f, 0.0f, 50.0f);
            GL.End();
            GL.Enable(EnableCap.Lighting); //reactivez lumina pt cine o foloseste la mine carcasa
        }

        static void Main(string[] args)
        {
            using (Prog prog = new Prog())
            {
                prog.Run(60.0);
            }
        }
    }
}