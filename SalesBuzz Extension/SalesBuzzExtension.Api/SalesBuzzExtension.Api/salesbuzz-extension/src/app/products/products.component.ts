import { CommonModule } from '@angular/common';
import { Component, OnInit, ViewChild } from '@angular/core';
import { Router } from '@angular/router';
import { PublicSdkModule } from 'salesbuzz-public-sdk';
import { AuthService } from '../auth/auth.service';
import { HttpPublicApiClient } from '../http-public-api-client';
import { ProductsColumns } from './products-columns';
import { SdkDataSource } from '../sdk-data-source';

@Component({
  selector: 'app-products', standalone: true,
  imports: [CommonModule, PublicSdkModule],
  templateUrl: './products.component.html',
  styleUrls: ['./products.component.scss']
})
export class ProductsComponent implements OnInit {
  @ViewChild('grid') grid: any;
  Columns = ProductsColumns;
  changeSet: any = { changesetArr: [] };
  navButtons: any = {};
  DataService!: SdkDataSource;

  constructor(private api: HttpPublicApiClient, private auth: AuthService, private router: Router) {}

  ngOnInit(): void {
    if (!this.auth.isLoggedIn) { this.router.navigateByUrl('/login'); return; }
    this.DataService = new SdkDataSource(this.api, this.Columns);
    this.DataService.read('');
  }

  get authUser() { return this.auth.user; }

  logout(): void { this.auth.logout(); this.router.navigateByUrl('/login'); }
}
