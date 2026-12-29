================================================================
PS Controller to USB HID / Serial Converter
================================================================

STM32F103C6T6 (CubeIDE / HAL) project. Reads standard wired digital and
analog-mode PlayStation 1/2 controllers, then emits a PC USB gamepad report
and a 115200-bps serial frame. Two controllers are supported.

Modes (P1: hold L1 + R1 for 30 ms to advance):
  1. 3-button (default after reset)
  2. Mega Drive 6-button / PC Engine
  3. SNES

P1 is exposed to the PC as a USB HID gamepad. USART2 sends both players in
the selected serial format. See TECHNICAL.txt for the wiring, PS serial
transaction, button mappings, and packet layouts.

Important power note:
  Do not connect the controller connector's 7.5-V pin. Use a regulated
  3.3-V supply sized for the controller current, and share ground with the
  STM32. Do not feed 5-V logic into STM32 GPIO.

USB D-/D+ use PA11/PA12. USART2 TX is PA2 (115200, 8-N-1).

PS controller connector pin mapping
----------------------------------------------------------------
The following mapping applies to the common 9-pin PlayStation controller
connector. Pin numbers below are controller-side connector pins, not STM32
pin numbers.

  PS pin 1 (DATA)    -> STM32 P1 PA5 / P2 PA7
  PS pin 2 (COMMAND) -> STM32 PA1, shared by P1 and P2
  PS pin 3 (VCC? / motor)  -> not connected
  PS pin 4 (GND)     -> STM32 GND
  PS pin 5 (+3.3V)   -> STM32 3.3-V supply
  PS pin 6 (ATT)     -> STM32 P1 PA4 / P2 PA6
  PS pin 7 (CLOCK)   -> STM32 PA3, shared by P1 and P2
  PS pin 8 (ACK)     -> not connected
  PS pin 9 (+7.5V)   -> never connect

For P1, connect pin 1 to PA5 and pin 6 to PA4.
For P2, connect pin 1 to PA7 and pin 6 to PA6.
Pins 2 and 7 are shared, and pins 2/4/7/5/6/1 must use the correct
connector-side pin numbering. Do not connect 7.5 V (pin 9) or 5 V logic
directly to STM32 GPIO. Confirm the cable or connector manufacturer's
pin numbering before wiring, as connector shells and rewired cables can differ.

P1 connection diagnostic
----------------------------------------------------------------
After rebuilding and reconnecting the USB cable:
  - PC13 LED flashes rapidly (about 100-ms intervals): P1 did not return
    the expected 0x5A controller response.
  - PC13 LED follows the normal mode blink pattern: P1 returned the
    controller response and the pad is being polled.

Rapid LED flashing means the electrical/protocol connection is not complete.
Check PA3 CLOCK, PA1 COMMAND, PA4 ATT, PA5 DATA, GND, and 3.3-V supply first.

License: MIT for project code. STM32 HAL, CMSIS, and USB middleware retain
their upstream licenses in the respective LICENSE files.
