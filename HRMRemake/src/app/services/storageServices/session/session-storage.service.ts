import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';

@Injectable({
  providedIn: 'root'
})
export class SessionStorage {

  constructor(@Inject(PLATFORM_ID) private platformId: Object) { }

  getItem(key: string): string | null {
    if (isPlatformBrowser(this.platformId)) 
    {
      try 
      {
      	  return sessionStorage.getItem(key);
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
        sessionStorage.setItem(key, value);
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
        sessionStorage.removeItem(key);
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
        sessionStorage.clear();
      }
      catch (err) 
      {
        console.error('Failed to clear session storage: ', err);
      }
    }
  }
}
