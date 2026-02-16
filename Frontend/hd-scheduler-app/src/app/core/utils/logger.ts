import { environment } from '../../../environments/environment';

/**
 * Environment-aware logger utility.
 * - In development: all logs pass through to console.
 * - In production: only warn and error are logged; log/info/debug are silenced.
 * 
 * Usage: Replace `console.log(...)` with `Logger.log(...)` in new code.
 * Existing console.log calls are automatically suppressed in production
 * via the `disableConsoleInProduction()` initializer.
 */
export class Logger {
  private static readonly isProduction = environment.production;

  static log(...args: any[]): void {
    if (!this.isProduction) {
      console.log(...args);
    }
  }

  static info(...args: any[]): void {
    if (!this.isProduction) {
      console.info(...args);
    }
  }

  static debug(...args: any[]): void {
    if (!this.isProduction) {
      console.debug(...args);
    }
  }

  static warn(...args: any[]): void {
    console.warn(...args); // Always show warnings
  }

  static error(...args: any[]): void {
    console.error(...args); // Always show errors
  }
}

/**
 * Call once at app startup (e.g., in main.ts) to suppress
 * console.log/info/debug in production builds.
 * console.warn and console.error are always preserved.
 */
export function disableConsoleInProduction(): void {
  if (environment.production) {
    console.log = () => {};
    console.info = () => {};
    console.debug = () => {};
    // console.warn and console.error are intentionally left active
  }
}
