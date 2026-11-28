// ConsoleApplication3.cpp : This file contains the 'main' function. Program execution begins and ends there.
//

#include <stdio.h>

int main() {
    int m[3][3] = { {1, 2, 3}, {4, 5, 6}, {7, 8, 9} };
    int res[3][3] = { 0 };

    for (int i = 0; i < 3; i++) {
        for (int j = 0; j < 3; j++) {
            for (int k = 0; k < 3; k++)
                res[i][j] += m[i][k] * m[k][j];

            printf("%d ", res[i][j]);
        }
        printf("\n");
    }

    return 0;
}