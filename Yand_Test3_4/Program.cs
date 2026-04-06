

using static System.Net.Mime.MediaTypeNames;

string InTxt = Console.ReadLine();
InTxt = InTxt.Trim();
int N = Int32.Parse(InTxt);


int[] X1 = new int[N];
int[] Y1 = new int[N];
int[] X2 = new int[N];
int[] Y2 = new int[N];
int[] X3 = new int[N];
int[] Y3 = new int[N];
int[] X4 = new int[N];
int[] Y4 = new int[N];

bool[] ansvers  =   new bool[N];

int[] buffer = new int[8];

for (int i = 0; i < N; i++)
{
    InTxt = Console.ReadLine();
    InTxt = InTxt.Trim();
    InTxt = InTxt.Replace("  ", " ");
    buffer = Array.ConvertAll(InTxt.Split(' '), int.Parse);
    X1[i] = buffer[0];
    Y1[i] = buffer[1];
    X2[i] = buffer[2];
    Y2[i] = buffer[3];
    X3[i] = buffer[4];
    Y3[i] = buffer[5];
    X4[i] = buffer[6];
    Y4[i] = buffer[7];
    ansvers[i] = false;
}

int dX1;
int dX2;
int dY1;
int dY2;

for (int i = 0; i < N; i++)
{
    dX1 = X1[i] - X2[i];
    dX2 = X3[i] - X4[i];
    dY1 = Y1[i] - Y2[i];
    dY2 = Y3[i] - Y4[i];
    if (dX1 == dX2 && dY1 == dY2)
    {
        ansvers[i]=true;
    }

    if (dX1 == dX2*(-1) && dY1 == dY2 * (-1))
    {
        ansvers[i] = true;
    }

}

for (int i = 0; i < N; i++)
{
    dX1 = X1[i] - X3[i];
    dX2 = X2[i] - X4[i];
    dY1 = Y1[i] - Y3[i];
    dY2 = Y2[i] - Y4[i];
    if (dX1 == dX2 && dY1 == dY2)
    {
        ansvers[i] = true;
    }

    if (dX1 == dX2 * (-1) && dY1 == dY2 * (-1))
    {
        ansvers[i] = true;
    }

}

for (int i = 0; i < N; i++)
{
    if (ansvers[i])
    {
        Console.WriteLine("YES");
    }
    else 
    {
        Console.WriteLine("NO"); 
    }
}
