#include <stdio.h>
#include <stdlib.h>

#include "common.h"
#include "platform.h"
#include "win_common.h"

void Platform_FatalError( const char* msg )
{
   char err[STRING_SIZE_DEFAULT];
   snprintf( err, STRING_SIZE_DEFAULT, "Fatal error: %s", msg );
   Platform_Log( err );
   MessageBoxA( 0, err, "Error", MB_OK | MB_ICONERROR );
   exit( 1 );
}
