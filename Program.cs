using System.ComponentModel;

var random = new Random();
int x = 1;   //無限ループ用
int y = 0;   //試行回数
double z = 0; //6が出た回数
double a = 0; //6が出る確率
double b = 0; //試行回数（計算用）
while (x == 1)
{
    int value = random.Next(1, 7);
    y++;
    b++;
    if (value == 6)
    {
        z++;
        Console.WriteLine('6');
        Console.WriteLine("試行回数"+y);
        a = z / b*100;
        Console.WriteLine("%=" + a);

    }
    
}



