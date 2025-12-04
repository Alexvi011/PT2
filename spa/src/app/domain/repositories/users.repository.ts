import { Query } from '@core-common/data-grid/requests/query.request';
import { ViGrid } from '@core-common/data-grid/views/grid.view';
import { ViDropdown } from '@core-modules/shared/views/dropdown.view';
import { ViUser } from '@core-modules/users/views/user.view';
import { ViUserDetail } from '@core-modules/users/views/user-detail.view';
import { CreateUserRequest } from '@core-modules/users/requests/user-create.request';
import { UpdateUserRequest } from '@core-modules/users/requests/user-update.request';

export abstract class UsersRepository {
	abstract getAll(query: Query): Promise<ViGrid<ViUser> | undefined>;

	abstract getById(id: number): Promise<ViUserDetail | undefined>;

	abstract create(request: CreateUserRequest): Promise<number>;

	abstract update(id: number, request: UpdateUserRequest): Promise<boolean>;

	abstract delete(id: number): Promise<boolean>;

	abstract getDropdown(): Promise<ViDropdown[]>;

	abstract validate(employee: number): Promise<ViUserDetail | undefined>;
}
