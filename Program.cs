using ImGuiNET;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;


partial class Program
{
    const int WD = 400;
    const int HG = 400;
    Image<Rgba32> img = new Image<Rgba32>(WD, HG);
    nint imgid = 0;
    int mass = 0;
    int a = 0;

    protected override void Render()
    {
        ImGui.Begin("Картинка");

        if (ImGui.Button("Закрыть")) Close();

        ImGui.InputInt("Масса (кг)", ref mass);
        ImGui.InputInt("Сторона куба (м)", ref a);

        Draw();
        RemoveImage("img");
        AddOrGetImagePointer("img", img, false, out imgid);
        ImGui.Image(imgid, new (WD, HG));

        ImGui.End();
    }

    void Draw()
    {
        img.Mutate(x => x.Fill(Color.LightSkyBlue));

        Color rectColor = Color.Blue;
        Color aColor = Color.Red;
        
        int rX  = 50;
        int rY  = 100;
        int rWD = 300;
        int RHG = 300;

        img.Mutate(x => x.Fill(rectColor, new RectangleF(rX, rY, rWD, RHG))); 

        if (mass > 0 && a>0)
        {
            int g = 10; 
            int pWater = 1000; 
            int V = a*a*a;

            int forceA = pWater * g * V; 
            int forceT = mass * g; 

            int cubeX;
            int cubeY;
            int cubeWD;
            int cubeHG;

            if (forceA > forceT)
            {
                cubeX = 200-a/2; 
                cubeY = rY-a/2;
                cubeWD  = cubeHG  = a;
            }
            else if (forceA == forceT) 
            {
                cubeX = 200-a/2; 
                cubeY = 250-a/2;
                cubeWD  = cubeHG  = a;
            }
            else 
            {
                cubeX = 200-a;; 
                cubeY = 400 - a/2; 
                cubeWD  = cubeHG  = a;
            }

            img.Mutate(x => x.Fill(aColor, new RectangleF(cubeX, cubeY, cubeWD, cubeHG))); 
        }
    }
}