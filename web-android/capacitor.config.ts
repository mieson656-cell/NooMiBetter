import type { CapacitorConfig } from '@capacitor/cli';
const config: CapacitorConfig = {
  appId: 'com.noomibetter.mobile',
  appName: 'NooMiBetter',
  webDir: 'dist',
  android: { allowMixedContent: false }
};
export default config;