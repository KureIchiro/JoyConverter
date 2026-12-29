/* USER CODE BEGIN Header */
/**
  ******************************************************************************
  * @file           : main.c
  * @brief          : Main program body
  ******************************************************************************
  * @attention
  *
  * Copyright (c) 2026 STMicroelectronics.
  * All rights reserved.
  *
  * This software is licensed under terms that can be found in the LICENSE file
  * in the root directory of this software component.
  * If no LICENSE file comes with this software, it is provided AS-IS.
  *
  ******************************************************************************
  */
/* USER CODE END Header */
/* Includes ------------------------------------------------------------------*/
#include "main.h"
#include "usb_device.h"

/* Private includes ----------------------------------------------------------*/
/* USER CODE BEGIN Includes */
#include "usbd_hid.h"
extern USBD_HandleTypeDef hUsbDeviceFS;
/* USER CODE END Includes */

/* Private typedef -----------------------------------------------------------*/
/* USER CODE BEGIN PTD */

/* USER CODE END PTD */

/* Private define ------------------------------------------------------------*/
/* USER CODE BEGIN PD */
#define PS_CLOCK_PORT  GPIOA
#define PS_CLOCK_PIN   GPIO_PIN_3
#define PS_COMMAND_PORT GPIOA
#define PS_COMMAND_PIN GPIO_PIN_1
#define PS1_ATT_PORT   GPIOA
#define PS1_ATT_PIN    GPIO_PIN_4
#define PS1_DATA_PORT  GPIOA
#define PS1_DATA_PIN   GPIO_PIN_5
#define PS2_ATT_PORT   GPIOA
#define PS2_ATT_PIN    GPIO_PIN_6
#define PS2_DATA_PORT  GPIOA
#define PS2_DATA_PIN   GPIO_PIN_7
#define LED_PORT       GPIOC
#define LED_PIN        GPIO_PIN_13
#define MODE_HOLD_MS    1000u
#define OUTPUT_PERIOD_MS 12u
/* USER CODE END PD */

/* Private macro -------------------------------------------------------------*/
/* USER CODE BEGIN PM */

/* USER CODE END PM */

/* Private variables ---------------------------------------------------------*/
UART_HandleTypeDef huart2;

/* USER CODE BEGIN PV */
typedef enum
{
  MODE_THREE_BUTTONS = 0,
  MODE_MD6,          /* 4-byte format: MD, PCE and SNES */
  MODE_COUNT
} ControllerMode;

enum
{
  PAD_UP = 1u << 0,
  PAD_DOWN = 1u << 1,
  PAD_LEFT = 1u << 2,
  PAD_RIGHT = 1u << 3,
  PAD_START = 1u << 4,
  PAD_SELECT = 1u << 5,
  PAD_CROSS = 1u << 6,
  PAD_CIRCLE = 1u << 7,
  PAD_SQUARE = 1u << 8,
  PAD_TRIANGLE = 1u << 9,
  PAD_L1 = 1u << 10,
  PAD_R1 = 1u << 11,
  PAD_L2 = 1u << 12,
  PAD_R2 = 1u << 13
};

typedef struct
{
  uint16_t keys;
  uint8_t valid;
} PadState;

static ControllerMode mode = MODE_MD6; /* MD and PCE emulators accept only the 4-byte format */
/* USER CODE END PV */

/* Private function prototypes -----------------------------------------------*/
void SystemClock_Config(void);
static void MX_GPIO_Init(void);
static void MX_USART2_UART_Init(void);
/* USER CODE BEGIN PFP */

/* USER CODE END PFP */

/* Private user code ---------------------------------------------------------*/
/* USER CODE BEGIN 0 */
static void delay_us(uint32_t us)
{
  uint32_t start = DWT->CYCCNT;
  uint32_t cycles = (SystemCoreClock / 1000000u) * us;
  while ((DWT->CYCCNT - start) < cycles)
  {
  }
}

static uint8_t psx_transfer_byte(uint8_t tx, GPIO_TypeDef *data_port, uint16_t data_pin)
{
  uint8_t rx = 0;
  for (uint8_t bit = 0; bit < 8; bit++)
  {
    HAL_GPIO_WritePin(PS_CLOCK_PORT, PS_CLOCK_PIN, GPIO_PIN_RESET);
    HAL_GPIO_WritePin(PS_COMMAND_PORT, PS_COMMAND_PIN,
                      (tx & (1u << bit)) ? GPIO_PIN_SET : GPIO_PIN_RESET);
    delay_us(5);
    HAL_GPIO_WritePin(PS_CLOCK_PORT, PS_CLOCK_PIN, GPIO_PIN_SET);
    delay_us(5);
    if (HAL_GPIO_ReadPin(data_port, data_pin) == GPIO_PIN_SET)
    {
      rx |= (uint8_t)(1u << bit);
    }
  }
  return rx;
}

static void psx_read_pad(GPIO_TypeDef *att_port, uint16_t att_pin,
                         GPIO_TypeDef *data_port, uint16_t data_pin, PadState *pad)
{
  static const uint8_t command[9] = {0x01, 0x42, 0, 0, 0, 0, 0, 0, 0};
  uint8_t response[9];

  pad->keys = 0;
  pad->valid = 0;
  HAL_GPIO_WritePin(att_port, att_pin, GPIO_PIN_RESET);
  delay_us(20);
  for (uint8_t i = 0; i < 9; i++)
  {
    response[i] = psx_transfer_byte(command[i], data_port, data_pin);
    delay_us(20); /* wait for the pad before the next byte */
  }
  HAL_GPIO_WritePin(att_port, att_pin, GPIO_PIN_SET);
  HAL_GPIO_WritePin(PS_CLOCK_PORT, PS_CLOCK_PIN, GPIO_PIN_SET);
  HAL_GPIO_WritePin(PS_COMMAND_PORT, PS_COMMAND_PIN, GPIO_PIN_SET);

  if (response[2] != 0x5A)
  {
    return;
  }
  pad->valid = 1;

  if ((response[3] & (1u << 0)) == 0) pad->keys |= PAD_SELECT;
  if ((response[3] & (1u << 3)) == 0) pad->keys |= PAD_START;
  if ((response[3] & (1u << 4)) == 0) pad->keys |= PAD_UP;
  if ((response[3] & (1u << 5)) == 0) pad->keys |= PAD_RIGHT;
  if ((response[3] & (1u << 6)) == 0) pad->keys |= PAD_DOWN;
  if ((response[3] & (1u << 7)) == 0) pad->keys |= PAD_LEFT;

  if ((response[4] & (1u << 0)) == 0) pad->keys |= PAD_L2;
  if ((response[4] & (1u << 1)) == 0) pad->keys |= PAD_R2;
  if ((response[4] & (1u << 2)) == 0) pad->keys |= PAD_L1;
  if ((response[4] & (1u << 3)) == 0) pad->keys |= PAD_R1;
  if ((response[4] & (1u << 4)) == 0) pad->keys |= PAD_TRIANGLE;
  if ((response[4] & (1u << 5)) == 0) pad->keys |= PAD_CIRCLE;
  if ((response[4] & (1u << 6)) == 0) pad->keys |= PAD_CROSS;
  if ((response[4] & (1u << 7)) == 0) pad->keys |= PAD_SQUARE;
}

static uint16_t mapped_buttons(const PadState *pad, ControllerMode selected_mode)
{
  uint16_t buttons = 0;
  if (selected_mode == MODE_THREE_BUTTONS)
  {
    if (pad->keys & PAD_CROSS) buttons |= 1u << 0;
    if (pad->keys & PAD_CIRCLE) buttons |= 1u << 1;
    if (pad->keys & PAD_SQUARE) buttons |= 1u << 2;
  }
  else
  {
    if (pad->keys & PAD_SQUARE) buttons |= 1u << 0;
    if (pad->keys & PAD_CROSS) buttons |= 1u << 1;
    if (pad->keys & PAD_CIRCLE) buttons |= 1u << 2;
    if (pad->keys & PAD_L1) buttons |= 1u << 3;
    if (pad->keys & PAD_TRIANGLE) buttons |= 1u << 4;
    if (pad->keys & PAD_R1) buttons |= 1u << 5;
    if (pad->keys & PAD_START) buttons |= 1u << 6;
    if (pad->keys & PAD_SELECT) buttons |= 1u << 7;
  }
  /* USB only: the serial formats have no L2 / R2 */
  if (pad->keys & PAD_L2) buttons |= 1u << 8;
  if (pad->keys & PAD_R2) buttons |= 1u << 9;
  return buttons;
}

static uint8_t encode_three_button(const PadState *pad, uint8_t player)
{
  uint8_t value = player ? 0x80u : 0;
  if ((pad->keys & PAD_UP) == 0) value |= 1u << 0;
  if ((pad->keys & PAD_DOWN) == 0) value |= 1u << 1;
  if ((pad->keys & PAD_LEFT) == 0) value |= 1u << 2;
  if ((pad->keys & PAD_RIGHT) == 0) value |= 1u << 3;
  if ((pad->keys & PAD_CROSS) == 0) value |= 1u << 4;
  if ((pad->keys & PAD_CIRCLE) == 0) value |= 1u << 5;
  if ((pad->keys & PAD_SQUARE) == 0) value |= 1u << 6;
  return value;
}

static void encode_extended(const PadState *pad, uint8_t player, uint8_t output[2])
{
  static const uint16_t common[6] =
    {PAD_UP, PAD_DOWN, PAD_LEFT, PAD_RIGHT, PAD_START, PAD_SELECT};
  /* A B C X Y Z: one PS button each. X / Z (SNES L / R) are L2 / R2 */
  static const uint16_t buttons[6] =
    {PAD_SQUARE, PAD_CROSS, PAD_CIRCLE, PAD_L2, PAD_TRIANGLE, PAD_R2};

  for (uint8_t group = 0; group < 2; group++)
  {
    uint8_t value = (uint8_t)(0x3Fu | (group << 6) | (player << 7));
    for (uint8_t bit = 0; bit < 6; bit++)
    {
      uint16_t key = (group == 0) ? common[bit] : buttons[bit];
      if (pad->keys & key)
      {
        value &= (uint8_t)~(1u << bit);
      }
    }
    output[group] = value;
  }
}

static uint8_t encode_hat(const PadState *pad)
{
  uint8_t directions = 0;
  if (pad->keys & PAD_UP) directions |= 1u;
  if (pad->keys & PAD_RIGHT) directions |= 2u;
  if (pad->keys & PAD_DOWN) directions |= 4u;
  if (pad->keys & PAD_LEFT) directions |= 8u;
  switch (directions)
  {
    case 1: return 0;
    case 3: return 1;
    case 2: return 2;
    case 6: return 3;
    case 4: return 4;
    case 12: return 5;
    case 8: return 6;
    case 9: return 7;
    default: return 8;
  }
}

static void set_led_for_mode(ControllerMode selected_mode, uint32_t tick)
{
  static const uint16_t blink_interval[MODE_COUNT] = {500u, 1000u};
  uint8_t led_on = ((tick / blink_interval[selected_mode]) & 1u) != 0;
  HAL_GPIO_WritePin(LED_PORT, LED_PIN, led_on ? GPIO_PIN_RESET : GPIO_PIN_SET);
}
/* USER CODE END 0 */

/**
  * @brief  The application entry point.
  * @retval int
  */
int main(void)
{

  /* USER CODE BEGIN 1 */

  /* USER CODE END 1 */

  /* MCU Configuration--------------------------------------------------------*/

  /* Reset of all peripherals, Initializes the Flash interface and the Systick. */
  HAL_Init();

  /* USER CODE BEGIN Init */

  /* USER CODE END Init */

  /* Configure the system clock */
  SystemClock_Config();

  /* USER CODE BEGIN SysInit */

  /* USER CODE END SysInit */

  /* Initialize all configured peripherals */
  MX_GPIO_Init();
  MX_USART2_UART_Init();
  MX_USB_DEVICE_Init();
  /* USER CODE BEGIN 2 */
  CoreDebug->DEMCR |= CoreDebug_DEMCR_TRCENA_Msk;
  DWT->CYCCNT = 0;
  DWT->CTRL |= DWT_CTRL_CYCCNTENA_Msk;

  PadState pads[2] = {{0}, {0}};
  uint32_t last_output_tick = HAL_GetTick();
  uint8_t mode_combo_held = 0;
  uint8_t mode_combo_done = 0;
  uint32_t mode_combo_tick = last_output_tick;
  /* USER CODE END 2 */

  /* Infinite loop */
  /* USER CODE BEGIN WHILE */
  while (1)
  {
    uint32_t current_tick = HAL_GetTick();
    psx_read_pad(PS1_ATT_PORT, PS1_ATT_PIN, PS1_DATA_PORT, PS1_DATA_PIN, &pads[0]);
    psx_read_pad(PS2_ATT_PORT, PS2_ATT_PIN, PS2_DATA_PORT, PS2_DATA_PIN, &pads[1]);

    uint8_t mode_combo_pressed =
      ((pads[0].keys & PAD_L1) != 0) &&
      ((pads[0].keys & PAD_R1) != 0);

    /* switch once after L1+R1 has been held for 1 second */
    if (!mode_combo_pressed)
    {
      mode_combo_held = 0;
      mode_combo_done = 0;
    }
    else if (!mode_combo_held)
    {
      mode_combo_held = 1;
      mode_combo_tick = current_tick;
    }
    else if (!mode_combo_done && (current_tick - mode_combo_tick >= MODE_HOLD_MS))
    {
      mode_combo_done = 1;
      mode = (ControllerMode)((mode + 1u) % MODE_COUNT);
      set_led_for_mode(mode, current_tick);
    }

    if (current_tick - last_output_tick >= OUTPUT_PERIOD_MS)
    {
      uint8_t serial_frame[4];
      uint8_t serial_size;
      if (mode == MODE_THREE_BUTTONS)
      {
        serial_frame[0] = encode_three_button(&pads[0], 0);
        serial_frame[1] = encode_three_button(&pads[1], 1);
        serial_size = 2;
      }
      else
      {
        encode_extended(&pads[0], 0, &serial_frame[0]);
        encode_extended(&pads[1], 1, &serial_frame[2]);
        serial_size = 4;
      }

      if (HAL_UART_Transmit(&huart2, serial_frame, serial_size, 5) != HAL_OK)
      {
        Error_Handler();
      }

      uint16_t buttons = mapped_buttons(&pads[0], mode);
      uint8_t report[2] = {0, 0}; /* must match the report descriptor in usbd_hid.c */
      report[0] = (uint8_t)(encode_hat(&pads[0]) | ((buttons & 0x0Fu) << 4));
      report[1] = (uint8_t)(buttons >> 4);
      uint8_t usb_status = USBD_HID_SendReport(&hUsbDeviceFS, report, sizeof(report));
      if (usb_status != USBD_OK && usb_status != USBD_BUSY)
      {
        Error_Handler();
      }

      last_output_tick = current_tick;
    }

    if (pads[0].valid)
    {
      set_led_for_mode(mode, current_tick);
    }
    else
    {
      uint8_t led_on = ((current_tick / 100u) & 1u) == 0;
      HAL_GPIO_WritePin(LED_PORT, LED_PIN, led_on ? GPIO_PIN_RESET : GPIO_PIN_SET);
    }
    HAL_Delay(1);

    /* USER CODE BEGIN 3 */
  }
  /* USER CODE END 3 */
}

/**
  * @brief System Clock Configuration
  * @retval None
  */
void SystemClock_Config(void)
{
  RCC_OscInitTypeDef RCC_OscInitStruct = {0};
  RCC_ClkInitTypeDef RCC_ClkInitStruct = {0};
  RCC_PeriphCLKInitTypeDef PeriphClkInit = {0};

  /** Initializes the RCC Oscillators according to the specified parameters
  * in the RCC_OscInitTypeDef structure.
  */
  RCC_OscInitStruct.OscillatorType = RCC_OSCILLATORTYPE_HSE;
  RCC_OscInitStruct.HSEState = RCC_HSE_ON;
  RCC_OscInitStruct.HSEPredivValue = RCC_HSE_PREDIV_DIV1;
  RCC_OscInitStruct.HSIState = RCC_HSI_ON;
  RCC_OscInitStruct.PLL.PLLState = RCC_PLL_ON;
  RCC_OscInitStruct.PLL.PLLSource = RCC_PLLSOURCE_HSE;
  RCC_OscInitStruct.PLL.PLLMUL = RCC_PLL_MUL6;
  if (HAL_RCC_OscConfig(&RCC_OscInitStruct) != HAL_OK)
  {
    Error_Handler();
  }

  /** Initializes the CPU, AHB and APB buses clocks
  */
  RCC_ClkInitStruct.ClockType = RCC_CLOCKTYPE_HCLK|RCC_CLOCKTYPE_SYSCLK
                              |RCC_CLOCKTYPE_PCLK1|RCC_CLOCKTYPE_PCLK2;
  RCC_ClkInitStruct.SYSCLKSource = RCC_SYSCLKSOURCE_PLLCLK;
  RCC_ClkInitStruct.AHBCLKDivider = RCC_SYSCLK_DIV1;
  RCC_ClkInitStruct.APB1CLKDivider = RCC_HCLK_DIV2;
  RCC_ClkInitStruct.APB2CLKDivider = RCC_HCLK_DIV1;

  if (HAL_RCC_ClockConfig(&RCC_ClkInitStruct, FLASH_LATENCY_1) != HAL_OK)
  {
    Error_Handler();
  }
  PeriphClkInit.PeriphClockSelection = RCC_PERIPHCLK_USB;
  PeriphClkInit.UsbClockSelection = RCC_USBCLKSOURCE_PLL;
  if (HAL_RCCEx_PeriphCLKConfig(&PeriphClkInit) != HAL_OK)
  {
    Error_Handler();
  }
}

/**
  * @brief USART2 Initialization Function
  * @param None
  * @retval None
  */
static void MX_USART2_UART_Init(void)
{

  /* USER CODE BEGIN USART2_Init 0 */

  /* USER CODE END USART2_Init 0 */

  /* USER CODE BEGIN USART2_Init 1 */

  /* USER CODE END USART2_Init 1 */
  huart2.Instance = USART2;
  huart2.Init.BaudRate = 115200;
  huart2.Init.WordLength = UART_WORDLENGTH_8B;
  huart2.Init.StopBits = UART_STOPBITS_1;
  huart2.Init.Parity = UART_PARITY_NONE;
  huart2.Init.Mode = UART_MODE_TX;
  huart2.Init.HwFlowCtl = UART_HWCONTROL_NONE;
  huart2.Init.OverSampling = UART_OVERSAMPLING_16;
  if (HAL_UART_Init(&huart2) != HAL_OK)
  {
    Error_Handler();
  }
  /* USER CODE BEGIN USART2_Init 2 */

  /* USER CODE END USART2_Init 2 */

}

/**
  * @brief GPIO Initialization Function
  * @param None
  * @retval None
  */
static void MX_GPIO_Init(void)
{
  GPIO_InitTypeDef GPIO_InitStruct = {0};
  /* USER CODE BEGIN MX_GPIO_Init_1 */

  /* USER CODE END MX_GPIO_Init_1 */

  /* GPIO Ports Clock Enable */
  __HAL_RCC_GPIOD_CLK_ENABLE();
  __HAL_RCC_GPIOA_CLK_ENABLE();
  __HAL_RCC_GPIOB_CLK_ENABLE();
  __HAL_RCC_GPIOC_CLK_ENABLE();

  HAL_GPIO_WritePin(GPIOA, PS_CLOCK_PIN|PS_COMMAND_PIN|PS1_ATT_PIN|PS2_ATT_PIN,
                    GPIO_PIN_SET);
  HAL_GPIO_WritePin(LED_PORT, LED_PIN, GPIO_PIN_SET);

  GPIO_InitStruct.Pin = PS_CLOCK_PIN|PS_COMMAND_PIN|PS1_ATT_PIN|PS2_ATT_PIN;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_HIGH;
  HAL_GPIO_Init(GPIOA, &GPIO_InitStruct);

  GPIO_InitStruct.Pin = PS1_DATA_PIN|PS2_DATA_PIN;
  GPIO_InitStruct.Mode = GPIO_MODE_INPUT;
  GPIO_InitStruct.Pull = GPIO_PULLUP;
  HAL_GPIO_Init(GPIOA, &GPIO_InitStruct);


  /* USER CODE BEGIN MX_GPIO_Init_2 */
  GPIO_InitStruct.Pin = LED_PIN;
  GPIO_InitStruct.Mode = GPIO_MODE_OUTPUT_PP;
  GPIO_InitStruct.Pull = GPIO_NOPULL;
  GPIO_InitStruct.Speed = GPIO_SPEED_FREQ_LOW;
  HAL_GPIO_Init(LED_PORT, &GPIO_InitStruct);
  /* USER CODE END MX_GPIO_Init_2 */
}

/* USER CODE BEGIN 4 */

/* USER CODE END 4 */

/**
  * @brief  This function is executed in case of error occurrence.
  * @retval None
  */
void Error_Handler(void)
{
  /* USER CODE BEGIN Error_Handler_Debug */
  /* User can add his own implementation to report the HAL error return state */
  __disable_irq();
  while (1)
  {
  }
  /* USER CODE END Error_Handler_Debug */
}
#ifdef USE_FULL_ASSERT
/**
  * @brief  Reports the name of the source file and the source line number
  *         where the assert_param error has occurred.
  * @param  file: pointer to the source file name
  * @param  line: assert_param error line source number
  * @retval None
  */
void assert_failed(uint8_t *file, uint32_t line)
{
  /* USER CODE BEGIN 6 */
  /* User can add his own implementation to report the file name and line number,
     ex: printf("Wrong parameters value: file %s on line %d\r\n", file, line) */
  /* USER CODE END 6 */
}
#endif /* USE_FULL_ASSERT */
