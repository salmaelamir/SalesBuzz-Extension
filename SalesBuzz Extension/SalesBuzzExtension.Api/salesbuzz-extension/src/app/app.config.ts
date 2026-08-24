import { ApplicationConfig, provideZoneChangeDetection } from "@angular/core";
import { provideRouter } from "@angular/router";
import { provideHttpClient } from "@angular/common/http";
import { PublicApiClient } from "@salesbuzz/public-sdk";
import { HttpPublicApiClient } from "./http-public-api-client";
import { routes } from "./app.routes";

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    provideHttpClient(),
    { provide: PublicApiClient, useClass: HttpPublicApiClient },
  ],
};
