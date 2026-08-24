import { BehaviorSubject, Observable, forkJoin, of, map, catchError } from 'rxjs';
import { IDataSource } from 'bi-interfaces';
import { API_BASE_URL } from './api-config';

export class SdkDataSource implements Partial<IDataSource> {
  Params: any[] = [];
  Key = 'ItemNo';
  Key2 = '';
  Key3 = '';
  Key4 = '';
  Key5 = '';
  Key6 = '';
  Columns: any[];
  Type = 'OData' as any;
  IsClientSideFilter = false;
  LocalData = false;
  data: any[] = [];
  HasPaging = true;

  // FIXED: use the state type from IDataSource
  state: IDataSource['state'] = {
    skip: 0,
    take: 20,
    sort: [],
  };

  loading = false;

  APIURL = `${API_BASE_URL}/items`;
  POSTAPIURL = `${API_BASE_URL}/items`;
  PUTAPIURL = `${API_BASE_URL}/items`;
  DELETEAPIURL = `${API_BASE_URL}/items`;

  excludeDataFromReq: string[] = [];
  excludeTimeFromReq: string[] = [];

  private subject = new BehaviorSubject<{
    data: any[];
    total: number;
  }>({
    data: [],
    total: 0,
  });

  constructor(
    private api: any,
    columns: any[],
  ) {
    this.Columns = columns;
  }

  subscribe(...args: any[]): any {
    return (this.subject as any).subscribe(...args);
  }

  read(filter = ''): void {
    this.loading = true;

    this.api
      .get(
        `${this.APIURL}${
          filter
            ? `?${filter.replace(/^\?/, '')}`
            : `?$skip=${this.state.skip}&$top=${this.state.take}&$count=true`
        }`,
      )
      .subscribe({
        next: (res: any) => {
          const rows = res?.value ?? res?.data ?? [];

          this.data = rows;

          this.subject.next({
            data: rows,
            total: res?.count ?? rows.length,
          });

          this.loading = false;
        },

        error: () => {
          this.subject.next({
            data: [],
            total: 0,
          });

          this.loading = false;
        },
      });
  }

  private normalizeId(id: string): string {
    return String(id).replace(/^'+|'+$/g, '');
  }

  add(data: any): Observable<any> {
    return this.api.post(this.POSTAPIURL!, data);
  }

  patch(data: any, id: string): Observable<any> {
    return this.api.patch(`${this.APIURL}/${encodeURIComponent(this.normalizeId(id))}`, data);
  }

  edit(data: any, id: string): Observable<any> {
    return this.patch(data, id);
  }

  delete(id: string): Observable<any> {
    return this.api.delete(`${this.APIURL}/${encodeURIComponent(this.normalizeId(id))}`);
  }

  get(url: string): Observable<any> {
    return this.api.get(url);
  }

  batch(created: any[], updated: any[], deleted: any[]): Observable<any> {
    const requests: Observable<any>[] = [];

    // CREATED
    for (const row of created ?? []) {
      requests.push(
        this.add(row.getRawValue ? row.getRawValue() : row).pipe(
          map((body: any) => ({
            status: 200,
            id: (row.getRawValue ? row.getRawValue() : row)[this.Key],
            body,
          })),
        ),
      );
    }

    // UPDATED
    for (const row of updated ?? []) {
      const value = row.getRawValue ? row.getRawValue() : row;

      requests.push(
        this.patch(value, value[this.Key]).pipe(
          map((body: any) => ({
            status: 200,
            id: value[this.Key],
            body,
          })),
        ),
      );
    }

    // DELETED
    for (const row of deleted ?? []) {
      const value = row.getRawValue ? row.getRawValue() : row;

      requests.push(
        this.delete(value[this.Key]).pipe(
          map((body: any) => ({
            status: 204,
            id: value[this.Key],
            body,
          })),
        ),
      );
    }

    return requests.length
      ? forkJoin(requests).pipe(
          map((responses: any[]) => ({
            responses,
          })),

          catchError((error: any) =>
            of({
              responses: [
                {
                  status: 400,
                  id: 0,
                  body: error?.error ?? error,
                },
              ],
            }),
          ),
        )
      : of({
          responses: [],
        });
  }

  formatAPIURLWithFilter(filter: string): string {
    return `${this.APIURL}?${filter}`;
  }

  formatFilter(filter: string): string {
    return filter;
  }
}
