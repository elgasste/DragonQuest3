cmake_minimum_required(VERSION 3.15)
project(DragonQuest3 LANGUAGES C)
set(CMAKE_C_STANDARD 99)

file(MAKE_DIRECTORY "${CMAKE_BINARY_DIR}")

enable_testing()
include_directories(src)

add_executable(DragonQuest3
   src/animation.c
   src/clock.c
   src/display.c
   src/entity.c
   src/game.c
   src/game_data.c
   src/game_input.c
   src/game_physics.c
   src/game_render.c
   src/input.c
   src/mem_arena.c
   src/npc.c
   src/pixel_buffer.c
   src/player.c
   src/sprite.c
   src/sprite_texture_set.c
   src/tile_map.c
   src/tile_texture_set.c
   src/utility.c
)

set_property(TARGET DragonQuest3 PROPERTY COMPILE_WARNING_AS_ERROR ON)

include(CheckIPOSupported)
check_ipo_supported(RESULT ipo_supported OUTPUT ipo_error LANGUAGES C)
if(ipo_supported)
   set_property(TARGET DragonQuest3 PROPERTY INTERPROCEDURAL_OPTIMIZATION_RELEASE TRUE)
else()
   message(WARNING "Release interprocedural optimization is unavailable: ${ipo_error}")
endif()

if(WIN32)
   # The platform fatal handler terminates; tests replace it with a returning mock.
   # Keep its implementation outside IPO so both error paths remain compilable.
   add_library(DragonQuest3FatalError OBJECT src/win_fatal_error.c)
   set_target_properties(DragonQuest3FatalError PROPERTIES
      COMPILE_WARNING_AS_ERROR ON
      INTERPROCEDURAL_OPTIMIZATION_RELEASE OFF)
   target_include_directories(DragonQuest3FatalError PRIVATE include)
   target_compile_options(DragonQuest3FatalError PRIVATE /W4)
   target_compile_definitions(DragonQuest3FatalError PRIVATE $<$<CONFIG:Debug>:WIN_DEBUG>)
   target_sources(DragonQuest3 PRIVATE
      $<TARGET_OBJECTS:DragonQuest3FatalError>
      src/win_diagnostics.c
      src/win_main.c
      src/win_platform.c
      src/win_test_game_data.c)
   set_target_properties(DragonQuest3 PROPERTIES WIN32_EXECUTABLE TRUE)
   target_compile_options(DragonQuest3 PRIVATE /W4)
   target_compile_definitions(DragonQuest3 PRIVATE $<$<CONFIG:Debug>:WIN_DEBUG>)
   target_link_libraries(DragonQuest3 PRIVATE winmm msimg32 shlwapi shell32)
endif()

add_custom_command(TARGET DragonQuest3 POST_BUILD
   COMMAND ${CMAKE_COMMAND} -E make_directory
      "$<TARGET_FILE_DIR:DragonQuest3>"
   COMMAND ${CMAKE_COMMAND} -E copy_if_different
      "${CMAKE_CURRENT_SOURCE_DIR}/assets/dw3.dw3d"
      "$<TARGET_FILE_DIR:DragonQuest3>/dw3.dw3d"
   VERBATIM)

target_include_directories(DragonQuest3 PRIVATE include)
target_include_directories(DragonQuest3 PRIVATE src)

add_subdirectory(test)
