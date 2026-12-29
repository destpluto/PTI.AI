#define _GNU_SOURCE
#include <stdio.h>
#include <string.h>

int main(void)
{
    char name[100];
    char *forbidden[] = {"junk", "blah", "nonsense"};
    int n = sizeof(forbidden) / sizeof(forbidden[0]);
    int i;

    printf("Hello, World!\n");
    printf("Enter your name: ");
    fgets(name, sizeof(name), stdin);

    for (i = 0; i < n; i++)
    {
        if (strcasestr(name, forbidden[i]) != NULL)
        {
            printf("You can't type that!\n");
            return 1;
        }
    }

    printf("Hello, World, including %s\n", name);
    return 0;
}
