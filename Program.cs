void MTAB(int k, int n, int[] s, int[] v, bool[] b)
{
    if (k>=n)
    {
        for (int i=0; i<n; i++)
        {
            Console.Write(s[i]+" ");
        }
        Console.WriteLine();
    } else
    {
        for (int i=0; i<n; i++)
        {
            if (b[i]) continue;
            if (k>=1)
            {
                if (s[k - 1] == v[i]) continue; //"plivim" pentru extra eficienta
            }
            b[i] = true;
            s[k] = v[i];
            MTAB(k + 1, n, s, v, b);
            b[i] = false;
        }
    }
}

void MTAB_helper(int[] v)
{
    MTAB(0, v.Length, new int[v.Length], v, new bool[v.Length]);
}

MTAB_helper([1, 1, 2, 7]);

