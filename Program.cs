// Task 1
/* int a=Convert.ToInt32(Console.ReadLine());
if (a < 100)
{
    System.Console.WriteLine((a*5/100)+a);
}
else if(a<200 && a>100){
    System.Console.WriteLine((a*7/100)+a);
}
else if (a > 200)
{
    System.Console.WriteLine((a*10/100)+a);
} */

// Task 2
/* int cnt=1;
int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i=0; i<a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < a; i++)
{
    cnt*=arr[i];
    System.Console.Write(arr[i]+ " + ");
}
System.Console.WriteLine(" = " + cnt); */

// Task 3
/* int maxindex=0;
int max=-999999999;
int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i=0; i<a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < a; i++)
{
    if (arr[i] > max)
    {
        max=arr[i];
        maxindex=i;
    }
}
System.Console.WriteLine(maxindex); */

// Task 4
/* int cnt=0;
int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i=0; i<a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < a; i++)
{
    cnt=0;
    for (int j = 0; j < a; j++)
{
    if (arr[i] == arr[j])
    {
        cnt++;
    }
}
if (cnt == 1)
    {
        System.Console.WriteLine(arr[i]);
    }
} */

// Task 5
/* int minindex=0;
int min=999999999;
int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i=0; i<a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < a; i++)
{
    if (arr[i] < min)
    {
        min=arr[i];
        minindex=i;
    }
}
System.Console.WriteLine(minindex); */

// Task 6
/* int cnt=0;
int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i=0; i<a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for (int i = 1; i < a - 1; i++)
{
    cnt=0;
    if(arr[i]>arr[i-1] && arr[i] > arr[i + 1])
    {
        cnt++;
    }
}
System.Console.WriteLine(cnt); */

// Task 8
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i=0; i<a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < a; i++)
{
    if (arr[i] % 2 != 0)
    {
        System.Console.Write(i + " ");
    }
} */

// Task 9
/* int n = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[n];
for(int i=0; i<n; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
int a=Convert.ToInt32(Console.ReadLine());
int b=Convert.ToInt32(Console.ReadLine());
for (int i = 0; i < n; i++)
{
    for (int j = a; j < b; j++)
    {
        if (arr[j] % 2 != 0)
        {
            System.Console.WriteLine(arr[j]);
        }
    }
} */

// Task 10
/* int a = Convert.ToInt32(Console.ReadLine());
int[] arr = new int[a];
for(int i=0; i<a; i++)
{
    arr[i]=Convert.ToInt32(Console.ReadLine());
}
for (int i = 0; i < a; i++)
{
    if (arr[i] % 2 != 0)
    {
        System.Console.Write(Math.Pow(arr[i], 2) + " ");
    }
} */