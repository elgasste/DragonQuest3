#if !defined( DQ_FILE_H )
#define DQ_FILE_H

#include "common.h"

typedef struct File_t
{
   void* stream;
   i32 size;
}
File_t;

#endif // DQ_FILE_H
