import { isPlatformBrowser } from '@angular/common';
import { Inject, Injectable, PLATFORM_ID } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class LocalStorageService 
{
  constructor(@Inject(PLATFORM_ID) private platformId: Object) { }
  
    getItem(key: string): string | null {
      if (isPlatformBrowser(this.platformId)) 
      {
        try
        {
            return localStorage.getItem(key);
        }
        catch (err) 
        {
          console.error('Failed to get item: ', err);
        }
      }
      return null;
    }
  
    setItem(key: string, value: string): void {
      if (isPlatformBrowser(this.platformId)) {
        try
        {
          localStorage.setItem(key, value);
        }
        catch (err) 
        {
          console.error('Failed to store item: ', err);
        }
      }
    }
  
    removeItem(key: string): void {
      if (isPlatformBrowser(this.platformId)) {
        try
        {
          localStorage.removeItem(key);
        }
        catch (err) 
        {
          console.error('Failed to remove item: ', err);
        }
      }
    }
  
    clear(): void {
      if (isPlatformBrowser(this.platformId)) {
        try
        {
          localStorage.clear();
        }
        catch (err) 
        {
          console.error('Failed to clear session storage: ', err);
        }
      }
    }
}
