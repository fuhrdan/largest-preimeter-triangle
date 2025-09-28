//*****************************************************************************
//** 976. Largest Perimeter Triangle                                leetcode **
//*****************************************************************************
//** Three sides in hand, a triangle we seek,                                **
//** Check if the largest is less than the sum of the weak.                  **
//** Sort them all down, find the fit that’s right,                          **
//** Or return back zero, no shape in sight.                                 **
//*****************************************************************************

// Sort descendint order
int cmp(const void* a, const void* b)
{
    return *(int*)b - *(int*)a;
}

int largestPerimeter(int* nums, int numsSize) {
    qsort(nums, numsSize, sizeof(int), cmp);

    for(int i = 0; i < numsSize - 2; i++)
    {
        int a = nums[i];
        int b = nums[i + 1];
        int c = nums[i + 2];
        
        if(a < b + c)
        {
            return a + b + c;
        }
    }
    return 0;
}