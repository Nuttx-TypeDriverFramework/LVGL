#include <lvgl/lvgl.h>
#include <src/osal/lv_os_private.h>

#if LV_USE_OS == LV_OS_WINDOWS && defined(_WIN32)

#include <process.h>
#include <stdlib.h>

typedef struct
{
  void (*callback)(void *);
  void *user_data;
} sim_thread_init_t;

static unsigned __stdcall sim_thread_entry(void *arg)
{
  sim_thread_init_t *init = (sim_thread_init_t *)arg;
  void (*cb)(void *) = init->callback;
  void *ud = init->user_data;
  free(init);
  cb(ud);
  return 0u;
}

lv_result_t lv_thread_init(lv_thread_t      *thread,
                           const char       *name,
                           lv_thread_prio_t  prio,
                           void (*callback)(void *),
                           size_t            stack_size,
                           void             *user_data)
{
  static const int prio_map[] =
  {
    [LV_THREAD_PRIO_LOWEST]  = THREAD_PRIORITY_LOWEST,
    [LV_THREAD_PRIO_LOW]     = THREAD_PRIORITY_BELOW_NORMAL,
    [LV_THREAD_PRIO_MID]     = THREAD_PRIORITY_NORMAL,
    [LV_THREAD_PRIO_HIGH]    = THREAD_PRIORITY_ABOVE_NORMAL,
    [LV_THREAD_PRIO_HIGHEST] = THREAD_PRIORITY_HIGHEST,
  };

  sim_thread_init_t *init;
  uintptr_t handle;

  (void)name;

  if (thread == NULL || callback == NULL)
    {
      return LV_RESULT_INVALID;
    }

  init = (sim_thread_init_t *)malloc(sizeof(sim_thread_init_t));
  if (init == NULL)
    {
      return LV_RESULT_INVALID;
    }

  init->callback  = callback;
  init->user_data = user_data;

  handle = _beginthreadex(NULL,
                          (unsigned)stack_size,
                          sim_thread_entry,
                          init,
                          0u,
                          NULL);
  if (handle == 0u)
    {
      free(init);
      return LV_RESULT_INVALID;
    }

  *thread = (HANDLE)handle;
  if ((size_t)prio < (sizeof(prio_map) / sizeof(prio_map[0])))
    {
      (void)SetThreadPriority(*thread, prio_map[prio]);
    }

  return LV_RESULT_OK;
}

lv_result_t lv_thread_delete(lv_thread_t *thread)
{
  if (thread == NULL || *thread == NULL)
    {
      return LV_RESULT_OK;
    }

  /* Gracefully join instead of TerminateThread(), which can orphan
   * CRT/heap locks and deadlock process exit on Windows.
   */
  (void)WaitForSingleObject(*thread, 3000u);
  CloseHandle(*thread);
  *thread = NULL;
  return LV_RESULT_OK;
}

lv_result_t lv_mutex_init(lv_mutex_t *mutex)
{
  if (mutex == NULL)
    {
      return LV_RESULT_INVALID;
    }

  InitializeCriticalSection(mutex);
  return LV_RESULT_OK;
}

lv_result_t lv_mutex_lock(lv_mutex_t *mutex)
{
  if (mutex == NULL)
    {
      return LV_RESULT_INVALID;
    }

  EnterCriticalSection(mutex);
  return LV_RESULT_OK;
}

lv_result_t lv_mutex_lock_isr(lv_mutex_t *mutex)
{
  return lv_mutex_lock(mutex);
}

lv_result_t lv_mutex_unlock(lv_mutex_t *mutex)
{
  if (mutex == NULL)
    {
      return LV_RESULT_INVALID;
    }

  LeaveCriticalSection(mutex);
  return LV_RESULT_OK;
}

lv_result_t lv_mutex_delete(lv_mutex_t *mutex)
{
  if (mutex == NULL)
    {
      return LV_RESULT_INVALID;
    }

  DeleteCriticalSection(mutex);
  return LV_RESULT_OK;
}

lv_result_t lv_thread_sync_init(lv_thread_sync_t *sync)
{
  if (sync == NULL)
    {
      return LV_RESULT_INVALID;
    }

  InitializeCriticalSection(&sync->cs);
  InitializeConditionVariable(&sync->cv);
  sync->v = false;
  return LV_RESULT_OK;
}

lv_result_t lv_thread_sync_wait(lv_thread_sync_t *sync)
{
  if (sync == NULL)
    {
      return LV_RESULT_INVALID;
    }

  EnterCriticalSection(&sync->cs);
  while (!sync->v)
    {
      (void)SleepConditionVariableCS(&sync->cv, &sync->cs, INFINITE);
    }
  sync->v = false;
  LeaveCriticalSection(&sync->cs);
  return LV_RESULT_OK;
}

lv_result_t lv_thread_sync_signal(lv_thread_sync_t *sync)
{
  if (sync == NULL)
    {
      return LV_RESULT_INVALID;
    }

  EnterCriticalSection(&sync->cs);
  sync->v = true;
  WakeAllConditionVariable(&sync->cv);
  LeaveCriticalSection(&sync->cs);
  return LV_RESULT_OK;
}

lv_result_t lv_thread_sync_signal_isr(lv_thread_sync_t *sync)
{
  return lv_thread_sync_signal(sync);
}

lv_result_t lv_thread_sync_delete(lv_thread_sync_t *sync)
{
  if (sync == NULL)
    {
      return LV_RESULT_INVALID;
    }

  DeleteCriticalSection(&sync->cs);
  return LV_RESULT_OK;
}

uint32_t lv_os_get_idle_percent(void)
{
  return lv_timer_get_idle();
}

void lv_sleep_ms(uint32_t ms)
{
  Sleep(ms);
}

#endif
