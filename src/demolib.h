// demolib.h

#ifndef DEMOLIB_H
#define DEMOLIB_H

#ifdef _WIN32
    #ifdef DEMOLIB_EXPORTS
        #define DEMOLIB_API __declspec(dllexport)
    #else
        #define DEMOLIB_API __declspec(dllimport)
    #endif
#else
    #define DEMOLIB_API
#endif

DEMOLIB_API int add(int a, int b);
DEMOLIB_API double multiply(double a, double b);
DEMOLIB_API long long add_loop(int iterations);
DEMOLIB_API double multiply_loop(int iterations);

#endif
