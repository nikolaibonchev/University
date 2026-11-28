// ConsoleApplication4.cpp : This file contains the 'main' function. Program execution begins and ends there.
// зад 1 - Основни функции за реализация

#include <stdio.h>
#include <stdlib.h>

// зад 3 - Повече цветове
char colors[][10] = {
    "RED",
    "Green",
    "Blue"
};
typedef struct n {
    int is_leaf;
    int threshold;
    int prediction;
    struct n* left;
    struct n* right;
}Node;

Node* DecisionNode(int threshold) {
    Node* node = (Node*)malloc(sizeof(Node));
    node->is_leaf = 0;
    node->threshold = threshold;
    node->prediction = -1;
    node->left = NULL;
    node->right = NULL;
    return node;
};

Node* LeafNode(int prediction) {
    Node* node = malloc(sizeof(Node));
    node->is_leaf = 1;
    node->threshold = -1;
    node->prediction = prediction;
    node->left = NULL;
    node->right = NULL;
    return node;
}

int classify(Node* root, int x) {
    if (root->is_leaf) {
        return root->prediction;
    }

    if (x < root->threshold) {
        return classify(root->left, x);
    }
    else
    {
        return classify(root->right, x);
    }
}

int main()
{
    /*
    Node* root = DecisionNode(2);
    root->left = LeafNode(1);
    root->right = DecisionNode(5);
    root->right->left = LeafNode(0);
    root->right->right = LeafNode(1);

    for (int i = 1; i <= 6; i++) {
        if (classify(root, i) == 0) {
            printf("\n%d, Green", i);
        }
        else
        {
            printf("\n%d, RED", i);
        }
    }*/

    // зад 2 - Автоматично генериране на дърво

    int train[][2] = {
        {1,1},
        {2,0},
        {3,0},
        {4,0},
        {5,1},
        {6,1}
    };

    Node* root = NULL;
    Node* p = NULL;
    int change;

    for (int i = 1; i <= 6; i++) {
        if (train[i - 1][1] != train[i][1]) {
            if (p == NULL) {
                root = DecisionNode(train[i][0]);
                root->left = LeafNode(train[i - 1][1]);
                p = root;
            }
            else
            {
                p->right = DecisionNode(train[i][0]);
                p = p->right;
                p = p->left = LeafNode(train[i - 1][1]);
                change = i;
            }
        }
    }
    p->right = LeafNode(train[change][1]);
    

    // зад 3
    int o;
    scanf("%d", &o);
    int result = classify(root, o);
    printf("%s\n", colors[result]);
}
