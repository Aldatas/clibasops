// demolib.c

#include "demolib.h"

int add(int a, int b)
{
    return a + b;
}

double multiply(double a, double b)
{
    return a * b;
}

long long add_loop(int iterations)
{
    long long result = 0;

    for (int i = 0; i < iterations; i++)
    {
        result += add(i, 2);
    }

    return result;
}

double multiply_loop(int iterations)
{
    double result = 0;

    for (int i = 1; i <= iterations; i++)
    {
        result += multiply(i, 1.000001);
    }

    return result;
}
